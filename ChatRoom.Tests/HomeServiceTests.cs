using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.Home;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class HomeServiceTests : UnitTestsBase
    {
        private IHomeService homeService;

        [SetUp]
        public void SetUp()
        {
            this.homeService = new HomeService(this.dbContext);
        }

        [Test]
        public async Task Test_GetUserRooms_ReturnsCorrectChatRooms()
        {
            HomeViewModel model = await this.homeService.GetUserRoomsAsync(this.testDb.GuestUser.Id);

            Assert.That(model, Is.Not.Null);
            Assert.That(model.ChatRooms, Has.Count.EqualTo(2));
            Assert.That(
                model.ChatRooms.Select(c => c.Id),
                Is.EquivalentTo(new[] { this.testDb.LondonChatRoom.Id, this.testDb.UniChatRoom.Id }));

            var londonRoom = model.ChatRooms.Single(c => c.Id == this.testDb.LondonChatRoom.Id);
            Assert.That(londonRoom.Name, Is.EqualTo(this.testDb.LondonChatRoom.Name));
            Assert.That(londonRoom.Owner, Is.EqualTo(this.testDb.GuestUser.UserName));

            HomeViewModel mariaModel = await this.homeService.GetUserRoomsAsync(this.testDb.UserMaria.Id);
            Assert.That(mariaModel.ChatRooms, Is.Empty);
        }
    }
}
