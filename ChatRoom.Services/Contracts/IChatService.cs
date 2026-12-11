using System.Threading.Tasks;

using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Contracts
{
    public interface IChatService
    {
        Task<ChatRoomModel> GetChatRoomAsync(int chatRoomId);

        Task<bool> IsMemberAsync(int chatRoomId, string userId);

        Task<ChatRoomViewModel> GetChatRoomDetailsAsync(int chatRoomId, string currentUserId);

        Task<int> CreateChatRoomAsync(string name, string ownerId);

        Task<bool> EditChatRoomAsync(int chatRoomId, string name, string ownerId);

        Task<bool> DeleteChatRoomAsync(int chatRoomId, string ownerId);
    }
}
