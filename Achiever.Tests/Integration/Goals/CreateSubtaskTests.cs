using System.Net;
using static Achiever.Shared.Goals.Endpoints.CreateSubtaskRequestModel;

namespace Achiever.Tests.Integration.Goals
{
    public class CreateSubtaskTests(AchieverApiFactory factory) : IClassFixture<AchieverApiFactory>
    {
        private readonly AchieverApiFactory _factory = factory;

        [Fact]
        public async Task CreateSubtask_Successful_Request()
        {
            // Arrange
            var client = await _factory.CreateSignedInClientAsync();
            var goalId = await client.CreateGoalAsync("Test Goal");
            var subtask = new SubTask { Title = "Test Subtask", Status = "New" };

            // Act
            var response = await client.PostAsJsonAsync("CreateSubtask", new CreateSubtaskRequest(goalId, subtask));

            // Assert
            response.EnsureSuccessStatusCode();
            var goal = await client.GetGoalAsync(goalId);
            goal.SubTasks.Should().ContainSingle().Which.Title.Should().Be("Test Subtask");
        }

        [Fact]
        public async Task CreateSubtask_OnOtherAccountsGoal_IsRejected()
        {
            // Arrange
            var owner = await _factory.CreateSignedInClientAsync();
            var otherAccount = await _factory.CreateSignedInClientAsync();
            var goalId = await owner.CreateGoalAsync("Owner's Goal");
            var subtask = new SubTask { Title = "Injected Subtask", Status = "New" };

            // Act
            var response = await otherAccount.PostAsJsonAsync("CreateSubtask", new CreateSubtaskRequest(goalId, subtask));

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
            var ownersGoal = await owner.GetGoalAsync(goalId);
            ownersGoal.SubTasks.Should().BeEmpty();
        }
    }
}
