using System.Collections.Generic;
using System.Threading.Tasks;

using ChatRoom.Data;

namespace ChatRoom.Services.Contracts
{
    public interface IUserService
    {
        Task<ICollection<ChatUser>> GetUsersToAddAsync(int chatRoomId);

        Task<ICollection<ChatUser>> GetUsersToRemoveAsync(int chatRoomId);

        Task<bool> AddUserToRoomAsync(int chatRoomId, string userId, string ownerId);

        Task<bool> RemoveUserFromRoomAsync(int chatRoomId, string userId, string ownerId);
    }
}
