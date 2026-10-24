using Achiever.Infrastructure.Database;
using Achiever.Services.Goals.Domain;
using Achiever.Services.Goals.Entities;
using static Achiever.Shared.Goals.Endpoints.GetGoalsRequestModel;

namespace Achiever.Tests.Integration.Goals
{
    public class GetGoalsTests(AchieverApiFactory factory) : IClassFixture<AchieverApiFactory>
    {
        private readonly AchieverApiFactory _factory = factory;

        [Fact]
        public async Task GetGoals_ReturnsOnlyTheSignedInAccountsGoals()
        {
            // Arrange
            var owner = await _factory.CreateSignedInClientAsync();
            var otherAccount = await _factory.CreateSignedInClientAsync();
            var goal1 = await owner.CreateGoalAsync("Test Goal 1");
            var goal2 = await owner.CreateGoalAsync("Test Goal 2");
            await otherAccount.CreateGoalAsync("Other Account's Goal");

            // Act
            var response = await owner.GetAsync("GetGoals");

            // Assert
            response.EnsureSuccessStatusCode();
            var resp = await response.Content.ReadFromJsonAsync<GetGoalsResponse>();
            var returnedGoals = resp!.Goals;
            returnedGoals.Should().HaveCount(2);
            returnedGoals.First(x => x.Id == goal1).Title.Should().Be("Test Goal 1");
            returnedGoals.First(x => x.Id == goal2).Title.Should().Be("Test Goal 2");
        }

        [Fact]
        public async Task GetAllAsync_WhenAnotherRequestOverlaps_ReturnsOnlyItsOwnAccountsGoals()
        {
            // Arrange
            var accountA = Guid.NewGuid();
            var accountB = Guid.NewGuid();
            using (var seed = _factory.Services.CreateScope())
            {
                var writeRepository = seed.ServiceProvider.GetRequiredService<IGoalWriteRepository>();
                await writeRepository.AddGoalAsync(new GoalEntity { Title = "Account A's Goal", AccountId = accountA }, CancellationToken.None);
                await writeRepository.AddGoalAsync(new GoalEntity { Title = "Account B's Goal", AccountId = accountB }, CancellationToken.None);
            }

            using var requestA = _factory.Services.CreateScope();
            using var requestB = _factory.Services.CreateScope();
            requestA.ServiceProvider.GetRequiredService<IAccountContext>().AccountId = accountA;
            requestB.ServiceProvider.GetRequiredService<IAccountContext>().AccountId = accountB;

            // Act
            var goals = await requestA.ServiceProvider.GetRequiredService<IGoalReadRepository>().GetAllAsync(CancellationToken.None);

            // Assert
            goals.Should().ContainSingle().Which.Title.Should().Be("Account A's Goal");
        }
    }
}
