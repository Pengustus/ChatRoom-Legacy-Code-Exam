using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    public class MessageServiceTests : UnitTestsBase
    {
        private IMessageService messageService;

        [SetUp]
        public void SetUp()
        {
            this.messageService = new MessageService(this.dbContext);
        }

        [Test]
        public async Task Test_SaveComment_AddsCorrectly()
        {
            const string content = "A brand new message";

            await this.messageService.CreateMessageAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id,
                content);

            Message message = await this.dbContext.Messages
                .SingleOrDefaultAsync(m => m.Content == content);

            Assert.That(message, Is.Not.Null);
            Assert.That(message.ChatRoomId, Is.EqualTo(this.testDb.LondonChatRoom.Id));
            Assert.That(message.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
        }
    }
}
