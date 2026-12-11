using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Message;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext dbContext;

        public ChatService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<ChatRoomModel> GetChatRoomAsync(int chatRoomId)
        {
            return await this.dbContext.ChatRooms
                .Where(c => c.Id == chatRoomId)
                .Select(c => new ChatRoomModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Owner = c.Owner.UserName,
                    OwnerId = c.OwnerId,
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> IsMemberAsync(int chatRoomId, string userId)
        {
            return await this.dbContext.ChatRoomsUsers
                .AnyAsync(cru => cru.ChatRoomId == chatRoomId && cru.ChatUserId == userId);
        }

        public async Task<ChatRoomViewModel> GetChatRoomDetailsAsync(int chatRoomId, string currentUserId)
        {
            string currentUserName = await this.dbContext.Users
                .Where(u => u.Id == currentUserId)
                .Select(u => u.UserName)
                .FirstOrDefaultAsync();

            return await this.dbContext.ChatRooms
                .AsSplitQuery()
                .Where(c => c.Id == chatRoomId)
                .Select(c => new ChatRoomViewModel
                {
                    Id = c.Id,
                    CurrentUser = currentUserName,
                    OwnerId = c.OwnerId,
                    Messages = c.Messages
                        .Select(m => new MessageViewModel
                        {
                            Content = m.Content,
                            Owner = m.Owner.UserName,
                        }),
                    Members = c.Members
                        .Select(m => m.ChatUser.UserName),
                })
                .FirstOrDefaultAsync();
        }

        public async Task<int> CreateChatRoomAsync(string name, string ownerId)
        {
            Data.ChatRoom room = new Data.ChatRoom
            {
                Name = name,
                OwnerId = ownerId,
            };

            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            this.dbContext.ChatRoomsUsers.Add(new ChatRoomUser
            {
                ChatRoomId = room.Id,
                ChatUserId = ownerId,
            });
            await this.dbContext.SaveChangesAsync();

            return room.Id;
        }

        public async Task<bool> EditChatRoomAsync(int chatRoomId, string name, string ownerId)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms.FindAsync(chatRoomId);
            if (room == null || room.OwnerId != ownerId)
            {
                return false;
            }

            room.Name = name;
            await this.dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteChatRoomAsync(int chatRoomId, string ownerId)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms.FindAsync(chatRoomId);
            if (room == null || room.OwnerId != ownerId)
            {
                return false;
            }

            // Remove dependants explicitly so the behaviour is the same with every
            // provider (the in-memory provider does not enforce cascade deletes).
            List<ChatRoomUser> members = await this.dbContext.ChatRoomsUsers
                .Where(cru => cru.ChatRoomId == chatRoomId)
                .ToListAsync();
            this.dbContext.ChatRoomsUsers.RemoveRange(members);

            List<Message> messages = await this.dbContext.Messages
                .Where(m => m.ChatRoomId == chatRoomId)
                .ToListAsync();
            this.dbContext.Messages.RemoveRange(messages);

            this.dbContext.ChatRooms.Remove(room);
            await this.dbContext.SaveChangesAsync();

            return true;
        }
    }
}
