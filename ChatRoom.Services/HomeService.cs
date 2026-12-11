using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Home;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class HomeService : IHomeService
    {
        private readonly ApplicationDbContext dbContext;

        public HomeService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<HomeViewModel> GetUserRoomsAsync(string userId)
        {
            List<int> chatRoomIds = await this.dbContext.ChatRoomsUsers
                .Where(cru => cru.ChatUserId == userId)
                .Select(cru => cru.ChatRoomId)
                .ToListAsync();

            List<ChatRoomModel> chatRooms = await this.dbContext.ChatRooms
                .Where(c => chatRoomIds.Contains(c.Id))
                .OrderBy(c => c.Name)
                .Select(c => new ChatRoomModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Owner = c.Owner.UserName,
                    OwnerId = c.OwnerId,
                })
                .ToListAsync();

            return new HomeViewModel
            {
                ChatRooms = chatRooms,
            };
        }
    }
}
