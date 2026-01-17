using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wojak.Domain.Entities;
using Wojak.Infrastructure.Persistance;

namespace Wojak.Infrastructure.Repositories.Friend;

public sealed class UserFriendRepository(AppDbContext dbContext) : IUserFriendRepository
{
    public async Task<UserFriend> AddAsync(UserFriend userFriend)
    {
        await dbContext.UserFriends.AddAsync(userFriend);
        dbContext.SaveChanges();

        return userFriend;
    }

    public async Task<bool> AddToFriendListAsync(UserFriend userFriend, User user, User friend)
    {

        await dbContext.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ContainsAnyAsync(User friend)
    {
        return await dbContext.UserFriends
        .AsNoTracking()
        .AnyAsync(
            m => 
            m.UserId == friend.Id || 
            m.FriendId == friend.Id
            );
    }

    public async Task<bool> ContainsAnyAsync(User user, User friend)
    {
        return await dbContext.UserFriends
            .AsNoTracking()
            .AnyAsync(
                m => (
                m.UserId == user.Id &&
                m.FriendId == friend.Id
                ) || (
                m.UserId == friend.Id &&
                m.FriendId == user.Id
                )
            );
    }

    public async Task<bool> DeleteAnyAsync(User user, User friend)
    {
        return await dbContext.UserFriends
            .Where(
            m => (
            m.UserId == user.Id &&
            m.FriendId == friend.Id
            )
            ||
            (
            m.FriendId == user.Id &&
            m.UserId == friend.Id
            )).ExecuteDeleteAsync() > 0;
    }

    public async Task<List<User>> GetAllFriends(User user)
    {
        return await dbContext.UserFriends
            .AsNoTracking()
            .Where(m => m.UserId == user.Id || m.FriendId == user.Id)
            .Select(m => m.UserId == user.Id ? m.Friend : m.User) 
            .ToListAsync();
    }
}
