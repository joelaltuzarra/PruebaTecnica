using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using PruebaTecnica.Application.Commands;
using PruebaTecnica.Application.Handlers;
using PruebaTecnica.Domain;
using PruebaTecnica.Infrastructure;
using Xunit;

namespace PruebaTecnica.Tests
{
    public class ProcessLoanCommandHandlerTests
    {
        private LoanBankDB GetDatabaseContext()
        {
            var connection = new Microsoft.Data.Sqlite.SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<LoanBankDB>()
                .UseSqlite(connection)
                .Options;

            var databaseContext = new LoanBankDB(options);
            databaseContext.Database.EnsureCreated();

            return databaseContext;
        }

        [Fact]
        public async Task ProcessLoan_ShouldApprove_WhenApproveIsTrue()
        {
            // Arrange
            var dbContext = GetDatabaseContext();
            var mockMemoryCache = new Mock<IMemoryCache>();
            var mockCacheEntry = new Mock<ICacheEntry>();

            // Populate Dummy User
            var user = Domain.Factories.UserFactory.CreateUser("Test User", "pwd123", "User");
            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();

            // Populate Dummy Loan Request
            var loan = Domain.Factories.LoanRequestFactory.CreateLoanRequest(user.Id, 1500, 12);
            dbContext.LoanRequests.Add(loan);
            await dbContext.SaveChangesAsync();

            mockMemoryCache
            .Setup(m => m.CreateEntry(It.IsAny<object>()))
            .Returns(mockCacheEntry.Object);

            var handler = new ProcessLoanCommandHandler(dbContext, mockMemoryCache.Object);
            var command = new ProcessLoanCommand { LoanId = loan.Id, Approve = true };

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result);

            var updatedLoan = await dbContext.LoanRequests.FindAsync(loan.Id);
            Assert.NotNull(updatedLoan);
            Assert.Equal(1, updatedLoan.State); // 1 = Approved
        }

        [Fact]
        public async Task ProcessLoan_ShouldReject_WhenApproveIsFalse()
        {
            // Arrange
            var dbContext = GetDatabaseContext();
            var mockMemoryCache = new Mock<IMemoryCache>();
            var mockCacheEntry = new Mock<ICacheEntry>();

            // Populate Dummy User
            var user = Domain.Factories.UserFactory.CreateUser("Test User 2", "pwd123", "User");
            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();

            // Populate Dummy Loan Request
            var loan = Domain.Factories.LoanRequestFactory.CreateLoanRequest(user.Id, 1500, 12);
            dbContext.LoanRequests.Add(loan);
            await dbContext.SaveChangesAsync();

            mockMemoryCache
            .Setup(m => m.CreateEntry(It.IsAny<object>()))
            .Returns(mockCacheEntry.Object);

            var handler = new ProcessLoanCommandHandler(dbContext, mockMemoryCache.Object);
            var command = new ProcessLoanCommand { LoanId = loan.Id, Approve = false };

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result);

            var updatedLoan = await dbContext.LoanRequests.FindAsync(loan.Id);
            Assert.NotNull(updatedLoan);
            Assert.Equal(2, updatedLoan.State); // 2 = Rejected
        }
    }
}