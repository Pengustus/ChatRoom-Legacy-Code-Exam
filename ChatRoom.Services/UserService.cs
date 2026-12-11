using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext dbContext;

        public UserService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<ICollection<ChatUser>> GetUsersToAddAsync(int chatRoomId)
        {
            List<string> memberIds = await this.dbContext.ChatRoomsUsers
                .Where(cru => cru.ChatRoomId == chatRoomId)
                .Select(cru => cru.ChatUserId)
                .ToListAsync();

            return await this.dbContext.Users
                .Where(u => !memberIds.Contains(u.Id))
                .OrderBy(u => u.UserName)
                .ToListAsync();
        }

        public async Task<ICollection<ChatUser>> GetUsersToRemoveAsync(int chatRoomId)
        {
            string ownerId = await this.dbContext.ChatRooms
                .Where(c => c.Id == chatRoomId)
                .Select(c => c.OwnerId)
                .FirstOrDefaultAsync();

            return await this.dbContext.ChatRoomsUsers
                .Where(cru => cru.ChatRoomId == chatRoomId && cru.ChatUserId != ownerId)
                .Select(cru => cru.ChatUser)
                .OrderBy(u => u.UserName)
                .ToListAsync();
        }

        public async Task<bool> AddUserToRoomAsync(int chatRoomId, string userId, string ownerId)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(ownerId))
            {
                return false;
            }

            Data.ChatRoom room = await this.dbContext.ChatRooms.FindAsync(chatRoomId);
            if (room == null || room.OwnerId != ownerId)
            {
                return false;
            }

            ChatUser user = await this.dbContext.Users.FindAsync(userId);
            if (user == null)
            {
                return false;
            }

            bool isMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(cru => cru.ChatRoomId == chatRoomId && cru.ChatUserId == userId);
            if (isMember)
            {
                return false;
            }

            this.dbContext.ChatRoomsUsers.Add(new ChatRoomUser
            {
                ChatRoomId = chatRoomId,
                ChatUserId = userId,
            });

            await this.dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveUserFromRoomAsync(int chatRoomId, string userId, string ownerId)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(ownerId))
            {
                return false;
            }

            Data.ChatRoom room = await this.dbContext.ChatRooms.FindAsync(chatRoomId);
            if (room == null || room.OwnerId != ownerId || room.OwnerId == userId)
            {
                return false;
            }

            ChatRoomUser membership = await this.dbContext.ChatRoomsUsers
                .FirstOrDefaultAsync(cru => cru.ChatRoomId == chatRoomId && cru.ChatUserId == userId);
            if (membership == null)
            {
                return false;
            }

            this.dbContext.ChatRoomsUsers.Remove(membership);
            await this.dbContext.SaveChangesAsync();

            return true;
        }
    }
}
