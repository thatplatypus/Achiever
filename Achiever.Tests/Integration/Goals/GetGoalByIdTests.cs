using System.Net;
using static Achiever.Shared.Goals.Endpoints.GetGoalByIdRequestModel;

namespace Achiever.Tests.Integration.Goals
{
    public class GetGoalByIdTests(AchieverApiFactory factory) : IClassFixture<AchieverApiFactory>
    {
        private readonly AchieverApiFactory _factory = factory;

        [Fact]
        public async Task GetGoalById_ReturnsCorrectGoal()
        {
            // Arrange
            var client = await _factory.CreateSignedInClientAsync();
            var goalId = await client.CreateGoalAsync("Test Goal");

            // Act
            var response = await client.GetGoalByIdAsync(goalId);

            // Assert
            response.EnsureSuccessStatusCode();
            var returnedGoal = await response.Content.ReadFromJsonAsync<GetGoalByIdResponse>();
            returnedGoal?.Goal.Should().NotBeNull();
            returnedGoal!.Goal.Title.Should().Be("Test Goal");
        }

        [Fact]
        public async Task GetGoalById_OtherAccountsGoal_ReturnsNotFound()
        {
            // Arrange
            var owner = await _factory.CreateSignedInClientAsync();
            var otherAccount = await _factory.CreateSignedInClientAsync();
            var goalId = await owner.CreateGoalAsync("Owner's Goal");

            // Act
            var response = await otherAccount.GetGoalByIdAsync(goalId);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetGoalById_WithoutSignedInUser_ReturnsUnauthorized()
        {
            // Arrange
            var owner = await _factory.CreateSignedInClientAsync();
            var goalId = await owner.CreateGoalAsync("Owner's Goal");
            var anonymous = _factory.CreateAnonymousClient();

            // Act
            var response = await anonymous.GetGoalByIdAsync(goalId);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetGoalById_SignedInUserNoLongerExists_ReturnsUnauthorized()
        {
            // Arrange
            var deletedUserEmail = $"{Guid.NewGuid()}@test";
            var deletedUser = await _factory.CreateSignedInClientAsync(deletedUserEmail);
            await _factory.DeleteUserAsync(deletedUserEmail);
            var owner = await _factory.CreateSignedInClientAsync();
            var goalId = await owner.CreateGoalAsync("Owner's Goal");

            // Act
            var response = await deletedUser.GetGoalByIdAsync(goalId);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetGoalById_EmptyId_ReturnsBadRequest()
        {
            // Arrange
            var client = await _factory.CreateSignedInClientAsync();

            // Act
            var response = await client.GetGoalByIdAsync(default);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task GetGoalById_GuidEmptyId_ReturnsBadRequest()
        {
            // Arrange
            var client = await _factory.CreateSignedInClientAsync();
            var goalId = Guid.Empty;

            // Act
            var response = await client.GetGoalByIdAsync(goalId);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}
