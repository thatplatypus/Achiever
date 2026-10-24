using System.Net;
using static Achiever.Shared.Goals.Requests.DeleteSubtaskRequestModels;

namespace Achiever.Tests.Integration.Goals
{
    public class DeleteSubtaskTests(AchieverApiFactory factory) : IClassFixture<AchieverApiFactory>
    {
        private readonly AchieverApiFactory _factory = factory;

        [Fact]
        public async Task DeleteSubtask_Successful_Request()
        {
            // Arrange
            var client = await _factory.CreateSignedInClientAsync();
            var goalId = await client.CreateGoalAsync("Test Goal", "Test Subtask");
            var subtaskId = (await client.GetGoalAsync(goalId)).SubTasks!.Single().Id;

            // Act
            var response = await client.PostAsJsonAsync("DeleteSubtask", new DeleteSubtaskRequest(subtaskId));

            // Assert
            response.EnsureSuccessStatusCode();
            var goal = await client.GetGoalAsync(goalId);
            goal.SubTasks.Should().BeEmpty();
        }

        [Fact]
        public async Task DeleteSubtask_OtherAccountsSubtask_IsNotDeleted()
        {
            // Arrange
            var owner = await _factory.CreateSignedInClientAsync();
            var otherAccount = await _factory.CreateSignedInClientAsync();
            var goalId = await owner.CreateGoalAsync("Owner's Goal", "Owner's Subtask");
            var subtaskId = (await owner.GetGoalAsync(goalId)).SubTasks!.Single().Id;

            // Act
            var response = await otherAccount.PostAsJsonAsync("DeleteSubtask", new DeleteSubtaskRequest(subtaskId));

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
            var ownersGoal = await owner.GetGoalAsync(goalId);
            ownersGoal.SubTasks.Should().ContainSingle().Which.Id.Should().Be(subtaskId);
        }
    }
}
