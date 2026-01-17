using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using SendGrid;
using Wojak.Application.Dtos.Friend;
using Wojak.Application.Dtos.Keys;
using Wojak.Application.Dtos.User;
using Wojak.Application.Mapping;
using Wojak.Application.Services.Sendgrid;
using Wojak.Application.UserState;
using Wojak.Domain.Entities;
using Wojak.Domain.Exceptions;
using Wojak.Infrastructure.Repositories.Friend;
using Wojak.Infrastructure.Repositories.Users;

namespace Wojak.Application.Services.Users;
public class UsersService(
    UserManager<User> userManager,
    SignInManager<User> signInManager,
    IUserContext userContext,
    ISendgridService sendgridService,
    IFriendRequestRepository friendRequestRepository,
    IUserFriendRepository userFriendRepository,
    IUsersRepository usersRepository,
    ILogger<UsersService> logger
    ) : IUsersService
{
    public async Task<Response?> AddUser(RegisterUserDto dto)
    {
        var isUserWithEmail = await userManager.FindByEmailAsync(dto.Email);
        if (isUserWithEmail is not null)
        {
            throw new AlreadyTakenException("Email is already in use");
        }


        var user = dto.ToEntity();

        var createUserResult = await userManager.CreateAsync(user, dto.Password);
        //       createUserResult.Errors.Contains("")
        if (createUserResult.Errors.Any(e => e.Code.Contains("DuplicateUserName")))
        {
            throw new AlreadyTakenException("Username is already in use");
        }

        if (!createUserResult.Succeeded)
        {
            throw new Exception("User not created");
        }

        return await SendConfirmation(dto.Email, user);

    }

    public async Task<Response> SendConfirmation(string email, User? user = null)
    {
        if (user is null)
        {
            user = await userManager.FindByEmailAsync(email);
        }
        if (user is null)
        {
            throw new NotFoundException($"User with email {email} doesn't  exist");
        }

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);

        return await sendgridService.SendConfirmationEmailAsync(user.Email!, user.Id, token);
    }

    public async Task<UserDto?> GetUser()
    {
        var currentUser = userContext.GetCurrentUser();
        if (currentUser is null)
        {
            return null;
        }

        var user = await userManager.FindByIdAsync(currentUser.Id);
        if (user is null)
        {
            return null;
        }

        var dto = user.ToUserDto();
        return dto;
    }

    public async Task<bool> UpdateUserAsync(UpdateUserDto dto)
    {
        var currentUser = userContext.GetCurrentUser();
        if (currentUser is null)
        {
            return false;
        }
        var user = await userManager.FindByIdAsync(currentUser.Id);
        if (user is null)
        {
            return false;
        }

        if (dto.username is not null)
        {
            user.UserName = dto.username;
        }

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return false;
        }
        return true;
    }

    public async Task ConfirmUserEmailAsync(string userId, string token)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            throw new NotFoundException($"User with id: {userId} doesn't exists!");
        }

        if (user.EmailConfirmed)
        {
            throw new AlreadyDoneException("Email has already been confirmed!");
        }

        var result = await userManager.ConfirmEmailAsync(user, token);
        if (!result.Succeeded)
        {
            throw new NotFoundException("Invalid token");
        }

    }
    public async Task MakeFriendRequestAsync(FriendRequestDto dto)
    {
        var currentUser = userContext.GetCurrentUser();
        if (currentUser is null)
        {
            throw new UnauthorizedException("User is not authenticated!");
        }

        var databaseUser = await userManager.FindByEmailAsync(currentUser.Email);
        if (databaseUser is null)
        {
            throw new NotFoundException("User not found");
        }


        var friend = await userManager.FindByEmailAsync(dto.email);
        if (friend is null)
        {
            throw new NotFoundException("Target not found");
        }

        if (databaseUser.Equals(friend))
            throw new WrongInputException("Cannot send to request to yourself!");

        if (await userFriendRepository.ContainsAnyAsync(databaseUser, friend))
            throw new AlreadyDoneException("Users are already friends");


        var isRequested = await friendRequestRepository.FindFriendRequestByUsersAsync(databaseUser.Id, friend.Id);


        switch (isRequested.Count())
        {
            case 0:
                var newFriendRequest = new FriendRequestDto(databaseUser.Email!).ToEntity(databaseUser, friend);
                await friendRequestRepository.AddAsync(newFriendRequest);
                break;
            case 1:
                var request = isRequested.First();
                if (request.SenderId.Equals(databaseUser.Id))
                {
                    throw new AlreadyDoneException("Request already done");
                }
                else
                {
                    await AcceptFriendAsync(friend, databaseUser);
                    break;
                }
            default:
                throw new Exception("Something went wrong");
        }
    }
    public async Task AcceptFriendAsync(User user, User acceptedFriend)
    {

        if (!await friendRequestRepository.DeleteAsync(user.Id, acceptedFriend.Id))
            throw new AlreadyDoneException("There is no request to accept");

        var userFriend = new UserFriend()
        {
            Friend = acceptedFriend,
            User = user,
            FriendId = acceptedFriend.Id,
            UserId = user.Id
        };
        userFriend = await userFriendRepository.AddAsync(userFriend);

        if (!await userFriendRepository.AddToFriendListAsync(userFriend, user, acceptedFriend))
            throw new NotFoundException("Cannot add to friendlist");
    }

    public async Task LoginAsync(LoginUserDto dto)
    {
        logger.LogInformation($"Getting user with username {dto.UserName}");
        var user = await usersRepository.GetByNameAsync(dto.UserName);
        if (user is null)
        {
            throw new UnauthorizedException("Incorrect login credentials!");
        }
        var result = await signInManager.PasswordSignInAsync(user, dto.Password, true, false);
        if (!result.Succeeded)
        {
            throw new UnauthorizedException("Incorrect login credentials!");
        }
    }

    public Task CheckAuth()
    {
        var user = userContext.GetCurrentUser();
        if (user is null)
        {
            throw new UnauthorizedException("User is not authenticated!");
        }
        logger.LogInformation($"Checking authentication of user {user.Id}");
        return Task.CompletedTask;
    }

    public async Task RemoveFriendAsync(FriendRequestDto dto)
    {
        var user = userContext.GetCurrentUser();
        if (user is null)
        {
            throw new UnauthorizedException("User is not authenticated!");
        }

        var dbuser = await userManager.FindByEmailAsync(user.Email);
        if (dbuser is null)
        {
            throw new NotFoundException("User not found");
        }

        var friend = await userManager.FindByEmailAsync(dto.email);
        if (friend is null)
        {
            throw new NotFoundException("Target not found");
        }

        if (!await userFriendRepository.DeleteAnyAsync(dbuser, friend))
            throw new AlreadyDoneException("Not friends already");

    }

    public async Task RemoveFriendRequestAsync(FriendRequestDto dto)
    {
        var user = userContext.GetCurrentUser();
        if (user is null)
        {
            throw new UnauthorizedAccessException("User not authenticated!");
        }

        var dbuser = await userManager.FindByEmailAsync(user.Email);
        if (dbuser is null)
        {
            throw new NotFoundException("User not found");
        }

        var friend = await userManager.FindByEmailAsync(dto.email);
        if (friend is null)
        {
            throw new NotFoundException("Target not found");
        }

        if (!await friendRequestRepository.DeleteAsync(friend.Id, dbuser.Id))
        {
            throw new AlreadyDoneException("Request already removed");
        }
    }

    public async Task<IEnumerable<UserDto>> GetFriends()
    {
        var friendsDto = new List<UserDto>();


        var user = userContext.GetCurrentUser();
        if (user is null)
        {
            throw new UnauthorizedAccessException("User not authenticated!");
        }

        var dbuser = await userManager.FindByEmailAsync(user.Email);
        if (dbuser is null)
        {
            throw new NotFoundException("Target not found");
        }

        var friends = await userFriendRepository.GetAllFriends(dbuser);

        //foreach (var friend in friends) 
        //    friendsDto.Add(friend.ToUserDto());

        friendsDto = friends.Select(
            m => m.ToUserDto()
            ).ToList();

        return friendsDto;

    }

    public async Task<IEnumerable<GetFriendRequestDto>> GetFriendRequestsAsync()
    {
        var currentUser = userContext.GetCurrentUser();
        if (currentUser is null)
        {
            throw new UnauthorizedException("Current user not authorized");
        }
        var user = await userManager.FindByIdAsync(currentUser.Id);
        if (user is null)
        {
            throw new Exception("Current user is not in the database");
        }

        var requests = await friendRequestRepository.GetFriendRequestByReceiverIdAsync(user.Id);

        return requests.Select(r => r.ToGetFrienRequestDto());

    }

    public async Task SaveKeyAsync(SaveKeyDto dto)
    {
        logger.LogInformation($"Saving public key of user {dto.UserId}");
        var user = await userManager.FindByIdAsync(dto.UserId);
        if (user is null)
        {
            throw new NotFoundException($"User with id {dto.UserId} not found");
        }
        user.PublicKey = dto.PublicKey;
        await usersRepository.SaveAsync();
    }
}
