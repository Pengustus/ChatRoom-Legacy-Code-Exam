using System.Threading.Tasks;

namespace ChatRoom.Services.Contracts
{
    public interface IMessageService
    {
        Task CreateMessageAsync(int chatRoomId, string ownerId, string content);
    }
}
