using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Tests.Common;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    public class UnitTestsBase
    {
        protected TestDb testDb;
        protected ApplicationDbContext dbContext;

        [SetUp]
        public async Task SetUpBase()
        {
            // Instantiate the testing db with a db context
            this.testDb = new TestDb();
            await this.testDb.SeedDatabaseAsync();
            this.dbContext = testDb.CreateDbContext();
        }

        [TearDown]
        public void TearDownBase()
        {
            this.dbContext?.Dispose();
        }
    }
}
