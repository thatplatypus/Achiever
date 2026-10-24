using System.Net;
using static Achiever.Shared.Goals.Endpoints.DeleteGoalRequestModel;

namespace Achiever.Tests.Integration.Goals
{
    public class DeleteGoalTests(AchieverApiFactory factory) : IClassFixture<AchieverApiFactory>
    {
        private readonly AchieverApiFactory _factory = factory;

        [Fact]
        public async Task DeleteGoal_Successful_Request()
        {
            // Arrange
            var client = await _factory.CreateSignedInClientAsync();
            var goalId = await client.CreateGoalAsync("Test Goal");

            // Act
            var response = await client.PostAsJsonAsync($"DeleteGoal", new DeleteGoalRequest(goalId));

            // Assert
            response.EnsureSuccessStatusCode();
            var deleteResponse = await response.Content.ReadFromJsonAsync<DeleteGoalResponse>();
            deleteResponse.Should().NotBeNull();
            deleteResponse.Success.Should().BeTrue();

            // Check that the goal was actually deleted
            var deletedGoal = await client.GetGoalByIdAsync(goalId);
            deletedGoal.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task DeleteGoal_OtherAccountsGoal_IsNotDeleted()
        {
            // Arrange
            var owner = await _factory.CreateSignedInClientAsync();
            var otherAccount = await _factory.CreateSignedInClientAsync();
            var goalId = await owner.CreateGoalAsync("Owner's Goal");

            // Act
            var response = await otherAccount.PostAsJsonAsync($"DeleteGoal", new DeleteGoalRequest(goalId));

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
            var ownersGoal = await owner.GetGoalAsync(goalId);
            ownersGoal.Title.Should().Be("Owner's Goal");
        }

        [Fact]
        public async Task DeleteGoal_EmptyId_ReturnsBadRequest()
        {
            // Arrange
            var client = await _factory.CreateSignedInClientAsync();

            // Act
            var response = await client.PostAsJsonAsync($"DeleteGoal", new DeleteGoalRequest(default));

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task DeleteGoal_GuidEmptyId_ReturnsBadRequest()
        {
            // Arrange
            var client = await _factory.CreateSignedInClientAsync();
            var goalId = Guid.Empty;

            // Act
            var response = await client.PostAsJsonAsync($"DeleteGoal", new DeleteGoalRequest(goalId));

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}
