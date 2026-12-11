using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;

namespace ChatRoom.Services
{
    public class MessageService : IMessageService
    {
        private readonly ApplicationDbContext dbContext;

        public MessageService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task CreateMessageAsync(int chatRoomId, string ownerId, string content)
        {
            this.dbContext.Messages.Add(new Message
            {
                ChatRoomId = chatRoomId,
                OwnerId = ownerId,
                Content = content,
            });

            await this.dbContext.SaveChangesAsync();
        }
    }
}
