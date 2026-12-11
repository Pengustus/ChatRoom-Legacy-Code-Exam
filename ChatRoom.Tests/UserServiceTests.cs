using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Services;
using ChatRoom.Services.Contracts;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    public class UserServiceTests : UnitTestsBase
    {
        private IUserService userService;

        [SetUp]
        public void SetUp()
        {
            this.userService = new UserService(this.dbContext);
        }

        [Test]
        public async Task Test_GetUsersToAdd_ReturnsCorrectUsers()
        {
            var users = await this.userService.GetUsersToAddAsync(this.testDb.LondonChatRoom.Id);

            Assert.That(users.Select(u => u.Id), Is.EquivalentTo(new[] { this.testDb.UserMaria.Id }));
            Assert.That(users.Any(u => u.Id == this.testDb.GuestUser.Id), Is.False);
            Assert.That(users.Any(u => u.Id == this.testDb.GuestUserTwo.Id), Is.False);
        }

        [Test]
        public async Task Test_AddUserToRoom_AddsCorrectly()
        {
            bool added = await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.UserMaria.Id,
                this.testDb.GuestUser.Id);

            Assert.That(added, Is.True);
            Assert.That(
                await this.dbContext.ChatRoomsUsers.AnyAsync(cru =>
                    cru.ChatRoomId == this.testDb.LondonChatRoom.Id &&
                    cru.ChatUserId == this.testDb.UserMaria.Id),
                Is.True);

            // Adding the same user again must not create a duplicate membership.
            bool addedAgain = await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.UserMaria.Id,
                this.testDb.GuestUser.Id);

            Assert.That(addedAgain, Is.False);
            Assert.That(
                await this.dbContext.ChatRoomsUsers.CountAsync(cru =>
                    cru.ChatRoomId == this.testDb.LondonChatRoom.Id &&
                    cru.ChatUserId == this.testDb.UserMaria.Id),
                Is.EqualTo(1));
        }

        [Test]
        public async Task Test_AddUserToRoom_RejectsNonOwnerAndInvalidRequests()
        {
            // GuestUserTwo is not the owner of the London room.
            bool notOwner = await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.UserMaria.Id,
                this.testDb.GuestUserTwo.Id);

            bool invalidRoom = await this.userService.AddUserToRoomAsync(
                9999,
                this.testDb.UserMaria.Id,
                this.testDb.GuestUser.Id);

            bool invalidUser = await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id,
                "missing-user-id",
                this.testDb.GuestUser.Id);

            Assert.That(notOwner, Is.False);
            Assert.That(invalidRoom, Is.False);
            Assert.That(invalidUser, Is.False);
            Assert.That(
                await this.dbContext.ChatRoomsUsers.AnyAsync(cru => cru.ChatUserId == this.testDb.UserMaria.Id),
                Is.False);
        }

        [Test]
        public async Task Test_GetUsersToRemove_ReturnsCorrectUsers()
        {
            var users = await this.userService.GetUsersToRemoveAsync(this.testDb.LondonChatRoom.Id);

            Assert.That(users.Select(u => u.Id), Is.EquivalentTo(new[] { this.testDb.GuestUserTwo.Id }));
            Assert.That(users.Any(u => u.Id == this.testDb.GuestUser.Id), Is.False);
            Assert.That(users.Any(u => u.Id == this.testDb.UserMaria.Id), Is.False);
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_RemovesCorrectly()
        {
            bool removed = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUserTwo.Id,
                this.testDb.GuestUser.Id);

            Assert.That(removed, Is.True);
            Assert.That(
                await this.dbContext.ChatRoomsUsers.AnyAsync(cru =>
                    cru.ChatRoomId == this.testDb.LondonChatRoom.Id &&
                    cru.ChatUserId == this.testDb.GuestUserTwo.Id),
                Is.False);

            // Removing the same membership again is not possible.
            bool removedAgain = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUserTwo.Id,
                this.testDb.GuestUser.Id);

            Assert.That(removedAgain, Is.False);
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_RejectsNonOwnerOwnerAndInvalidRequests()
        {
            // GuestUserTwo is not the owner of the London room.
            bool notOwner = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUserTwo.Id,
                this.testDb.GuestUserTwo.Id);

            // An owner cannot remove themselves from their own room.
            bool removeOwner = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id,
                this.testDb.GuestUser.Id);

            bool invalidRoom = await this.userService.RemoveUserFromRoomAsync(
                9999,
                this.testDb.GuestUserTwo.Id,
                this.testDb.GuestUser.Id);

            bool invalidUser = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                "missing-user-id",
                this.testDb.GuestUser.Id);

            Assert.That(notOwner, Is.False);
            Assert.That(removeOwner, Is.False);
            Assert.That(invalidRoom, Is.False);
            Assert.That(invalidUser, Is.False);

            Assert.That(
                await this.dbContext.ChatRoomsUsers.AnyAsync(cru =>
                    cru.ChatRoomId == this.testDb.LondonChatRoom.Id &&
                    cru.ChatUserId == this.testDb.GuestUserTwo.Id),
                Is.True);
            Assert.That(
                await this.dbContext.ChatRoomsUsers.AnyAsync(cru =>
                    cru.ChatRoomId == this.testDb.LondonChatRoom.Id &&
                    cru.ChatUserId == this.testDb.GuestUser.Id),
                Is.True);
        }
    }
}
