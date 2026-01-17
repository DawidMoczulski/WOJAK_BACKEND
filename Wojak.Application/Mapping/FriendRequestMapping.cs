namespace Wojak.Application.Mapping;

using Wojak.Application.Dtos.Friend;
using Wojak.Domain.Entities;

public static class FriendRequestMapping
{
    public static FriendRequestDto toDto(this FriendRequest friendRequest)
    {
        return new FriendRequestDto(friendRequest.Receiver.Email!);
    }

    public static GetFriendRequestDto ToGetFrienRequestDto(this FriendRequest request)
    {
        return new GetFriendRequestDto(request.Sender.Email!, request.Sender.UserName!);
    }

    public static FriendRequest ToEntity(this FriendRequestDto friendRequestDto, User sender, User receiver)
    {
        return new FriendRequest
        {
            Sender = sender,
            Receiver = receiver,
            SenderId = sender.Id,
            ReceiverId = receiver.Id
        };
    }
}
