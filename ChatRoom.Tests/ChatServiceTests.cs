using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class ChatServiceTests : UnitTestsBase
    {
        private IChatService chatService;

        [SetUp]
        public void SetUp()
        {
            this.chatService = new ChatService(this.dbContext);
        }

        [Test]
        public async Task Test_GetChatRoom_ReturnsCorrectInfo()
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(this.testDb.LondonChatRoom.Id);

            Assert.That(room, Is.Not.Null);
            Assert.That(room.Id, Is.EqualTo(this.testDb.LondonChatRoom.Id));
            Assert.That(room.Name, Is.EqualTo(this.testDb.LondonChatRoom.Name));
            Assert.That(room.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
            Assert.That(room.Owner, Is.EqualTo(this.testDb.GuestUser.UserName));

            ChatRoomModel missingRoom = await this.chatService.GetChatRoomAsync(9999);
            Assert.That(missingRoom, Is.Null);
        }

        [Test]
        public async Task Test_IsMember_ReturnsCorrectResult()
        {
            bool existingMember = await this.chatService.IsMemberAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id);

            bool nonMember = await this.chatService.IsMemberAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.UserMaria.Id);

            bool missingRoom = await this.chatService.IsMemberAsync(9999, this.testDb.GuestUser.Id);

            Assert.That(existingMember, Is.True);
            Assert.That(nonMember, Is.False);
            Assert.That(missingRoom, Is.False);
        }

        [Test]
        public async Task Test_GetChatDetails_ReturnsCorrectInfo()
        {
            Data.ChatRoom room = this.testDb.LondonChatRoom;

            this.dbContext.Messages.Add(new Message
            {
                Content = "Hello from the test",
                ChatRoomId = room.Id,
                OwnerId = this.testDb.GuestUser.Id,
            });
            await this.dbContext.SaveChangesAsync();

            ChatRoomViewModel model = await this.chatService.GetChatRoomDetailsAsync(room.Id, this.testDb.GuestUser.Id);

            Assert.That(model, Is.Not.Null);
            Assert.That(model.Id, Is.EqualTo(room.Id));
            Assert.That(model.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
            Assert.That(model.CurrentUser, Is.EqualTo(this.testDb.GuestUser.UserName));
            Assert.That(
                model.Members,
                Is.EquivalentTo(new[] { this.testDb.GuestUser.UserName, this.testDb.GuestUserTwo.UserName }));
            Assert.That(model.Messages.Select(m => m.Content), Does.Contain("Hello from the test"));
        }

        [Test]
        public async Task Test_SaveChatRoom_AddsCorrectly()
        {
            const string roomName = "Test Chat Room";

            int roomId = await this.chatService.CreateChatRoomAsync(roomName, this.testDb.GuestUser.Id);

            Data.ChatRoom room = await this.dbContext.ChatRooms
                .Include(c => c.Members)
                .FirstOrDefaultAsync(c => c.Id == roomId);

            Assert.That(room, Is.Not.Null);
            Assert.That(room.Name, Is.EqualTo(roomName));
            Assert.That(room.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
            Assert.That(room.Members.Select(m => m.ChatUserId), Does.Contain(this.testDb.GuestUser.Id));
        }

        [Test]
        public async Task Test_DeleteChatRoom_RemovesCorrectly()
        {
            Data.ChatRoom room = this.testDb.UniChatRoom;

            this.dbContext.Messages.Add(new Message
            {
                Content = "This message should be deleted too",
                ChatRoomId = room.Id,
                OwnerId = this.testDb.GuestUserTwo.Id,
            });
            await this.dbContext.SaveChangesAsync();

            bool deleted = await this.chatService.DeleteChatRoomAsync(room.Id, this.testDb.GuestUserTwo.Id);

            Assert.That(deleted, Is.True);
            Assert.That(await this.dbContext.ChatRooms.AnyAsync(c => c.Id == room.Id), Is.False);
            Assert.That(await this.dbContext.ChatRoomsUsers.AnyAsync(cru => cru.ChatRoomId == room.Id), Is.False);
            Assert.That(await this.dbContext.Messages.AnyAsync(m => m.ChatRoomId == room.Id), Is.False);

            bool deletedByNonOwner = await this.chatService.DeleteChatRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUserTwo.Id);

            Assert.That(deletedByNonOwner, Is.False);
            Assert.That(await this.dbContext.ChatRooms.AnyAsync(c => c.Id == this.testDb.LondonChatRoom.Id), Is.True);
        }

        [Test]
        public async Task Test_EditChatRoom_ChangesCorrectly()
        {
            const string newName = "Renamed Room";

            bool edited = await this.chatService.EditChatRoomAsync(
                this.testDb.LondonChatRoom.Id,
                newName,
                this.testDb.GuestUser.Id);

            Assert.That(edited, Is.True);

            Data.ChatRoom room = await this.dbContext.ChatRooms.FindAsync(this.testDb.LondonChatRoom.Id);
            Assert.That(room.Name, Is.EqualTo(newName));

            bool editedByNonOwner = await this.chatService.EditChatRoomAsync(
                this.testDb.LondonChatRoom.Id,
                "Hacked name",
                this.testDb.GuestUserTwo.Id);

            Assert.That(editedByNonOwner, Is.False);
            Assert.That(room.Name, Is.EqualTo(newName));
        }
    }
}
