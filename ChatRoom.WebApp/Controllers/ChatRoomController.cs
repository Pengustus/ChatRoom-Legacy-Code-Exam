using System.Threading.Tasks;

using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.WebApp.Claims;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    [Authorize]
    public class ChatRoomController : Controller
    {
        private readonly IChatService chatService;
        private readonly IUserService userService;

        public ChatRoomController(
            IChatService chatService,
            IUserService userService)
        {
            this.chatService = chatService;
            this.userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(id);
            if (room == null)
            {
                return this.NotFound();
            }

            string currentUserId = this.User.Id();
            if (!await this.chatService.IsMemberAsync(id, currentUserId))
            {
                return this.Unauthorized();
            }

            ChatRoomViewModel model = await this.chatService.GetChatRoomDetailsAsync(id, currentUserId);
            if (model == null)
            {
                return this.NotFound();
            }

            return this.View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ChatRoomFormModel model = new ChatRoomFormModel();

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ChatRoomFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            await this.chatService.CreateChatRoomAsync(model.Name, this.User.Id());

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(id);
            if (room == null)
            {
                return this.NotFound();
            }

            if (room.OwnerId != this.User.Id())
            {
                return this.Unauthorized();
            }

            return this.View(room);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(ChatRoomModel model)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(model.Id);
            if (room == null)
            {
                return this.NotFound();
            }

            string currentUserId = this.User.Id();
            if (room.OwnerId != currentUserId)
            {
                return this.Unauthorized();
            }

            await this.chatService.DeleteChatRoomAsync(model.Id, currentUserId);

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(id);
            if (room == null)
            {
                return this.NotFound();
            }

            if (room.OwnerId != this.User.Id())
            {
                return this.Unauthorized();
            }

            ChatRoomFormModel model = new ChatRoomFormModel
            {
                Name = room.Name,
            };

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ChatRoomFormModel model)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(id);
            if (room == null)
            {
                return this.NotFound();
            }

            string currentUserId = this.User.Id();
            if (room.OwnerId != currentUserId)
            {
                return this.Unauthorized();
            }

            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            await this.chatService.EditChatRoomAsync(id, model.Name, currentUserId);

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> AddUser(int chatRoomId)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(chatRoomId);
            if (room == null)
            {
                return this.NotFound();
            }

            if (room.OwnerId != this.User.Id())
            {
                return this.Unauthorized();
            }

            UserFormModel model = new UserFormModel
            {
                Id = room.Id,
                RoomName = room.Name,
                Users = await this.userService.GetUsersToAddAsync(chatRoomId),
            };

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(string userId, UserFormModel model)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(model.Id);
            if (room == null)
            {
                return this.NotFound();
            }

            string currentUserId = this.User.Id();
            if (room.OwnerId != currentUserId)
            {
                return this.Unauthorized();
            }

            bool added = await this.userService.AddUserToRoomAsync(model.Id, userId, currentUserId);
            if (!added)
            {
                return this.RedirectToAction(nameof(this.AddUser), new { chatRoomId = model.Id });
            }

            return this.RedirectToAction(nameof(this.Details), new { id = model.Id });
        }

        [HttpGet]
        public async Task<IActionResult> RemoveUser(int chatRoomId)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(chatRoomId);
            if (room == null)
            {
                return this.NotFound();
            }

            if (room.OwnerId != this.User.Id())
            {
                return this.Unauthorized();
            }

            UserFormModel model = new UserFormModel
            {
                Id = room.Id,
                RoomName = room.Name,
                Users = await this.userService.GetUsersToRemoveAsync(chatRoomId),
            };

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> RemoveUser(string userId, UserFormModel model)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(model.Id);
            if (room == null)
            {
                return this.NotFound();
            }

            string currentUserId = this.User.Id();
            if (room.OwnerId != currentUserId)
            {
                return this.Unauthorized();
            }

            bool removed = await this.userService.RemoveUserFromRoomAsync(model.Id, userId, currentUserId);
            if (!removed)
            {
                return this.RedirectToAction(nameof(this.RemoveUser), new { chatRoomId = model.Id });
            }

            return this.RedirectToAction(nameof(this.Details), new { id = model.Id });
        }
    }
}
