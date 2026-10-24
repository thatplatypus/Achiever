using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Json;
using Achiever.Shared.Goals.Endpoints;
using Achiever.Shared.Goals.ViewModels;
using static Achiever.Shared.Goals.Endpoints.UpdateGoalRequestModel;
using FluentAssertions;
using Achiever.Infrastructure.Endpoints;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace Achiever.Tests.Integration.Goals
{
    public class UpdateGoalTests(AchieverApiFactory factory) : IClassFixture<AchieverApiFactory>
    {
        private readonly AchieverApiFactory _factory = factory;

        [Fact]
        public async Task UpdateGoal_Successful_Request()
        {
            // Arrange
            var client = await _factory.CreateSignedInClientAsync();
            var goalId = await client.CreateGoalAsync("Test Goal");

            var updatedGoal = new Goal()
            {
                Id = goalId,
                Title = "Updated Test Goal",
            };

            // Act
            var response = await client.PutAsJsonAsync($"UpdateGoal", new UpdateGoalRequest(updatedGoal));
            var repoGoal = await client.GetGoalAsync(goalId);

            // Assert
            response.EnsureSuccessStatusCode();
            var returnedGoal = await response.Content.ReadFromJsonAsync<UpdateGoalResponse>();
            returnedGoal.Should().NotBeNull();
            returnedGoal.Id.Should().Be(updatedGoal.Id.Value);
            repoGoal.Should().NotBeNull();
            repoGoal.Title.Should().Be(updatedGoal.Title);
            repoGoal.Id.Should().Be(updatedGoal.Id.Value);
        }

        [Fact]
        public async Task UpdateGoal_OtherAccountsGoal_ReturnsNotFound()
        {
            // Arrange
            var owner = await _factory.CreateSignedInClientAsync();
            var otherAccount = await _factory.CreateSignedInClientAsync();
            var goalId = await owner.CreateGoalAsync("Owner's Goal");

            var updatedGoal = new Goal()
            {
                Id = goalId,
                Title = "Overwritten",
            };

            // Act
            var response = await otherAccount.PutAsJsonAsync($"UpdateGoal", new UpdateGoalRequest(updatedGoal));

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
            var ownersGoal = await owner.GetGoalAsync(goalId);
            ownersGoal.Title.Should().Be("Owner's Goal");
        }

        [Fact]
        public async Task UpdateGoal_EmptyTitle_ReturnsBadRequest()
        {
            // Arrange
            var client = await _factory.CreateSignedInClientAsync();
            var goalId = await client.CreateGoalAsync("Test Goal");

            var updatedGoal = new Goal()
            {
                Id = goalId,
                Title = "",
            };

            // Act
            var response = await client.PutAsJsonAsync($"UpdateGoal", new UpdateGoalRequest(updatedGoal));

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task UpdateGoal_EmptySubTaskTitle_ReturnsBadRequest()
        {
            // Arrange
            var client = await _factory.CreateSignedInClientAsync();
            var goalId = await client.CreateGoalAsync("Test Goal");

            var updatedGoal = new Goal()
            {
                Id = goalId,
                Title = "Updated Goal",
                SubTasks = new List<SubTask> { new SubTask { Title = "" } }
            };

            // Act
            var response = await client.PutAsJsonAsync($"UpdateGoal", new UpdateGoalRequest(updatedGoal));

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task UpdateGoal_EmptyId_ReturnsBadRequest()
        {
            // Arrange
            var client = await _factory.CreateSignedInClientAsync();
            var goalId = await client.CreateGoalAsync("Test Goal");

            var updatedGoal = new Goal()
            {
                Id = Guid.Empty,  // Empty Id
                Title = "Updated Goal",
            };

            // Act
            var response = await client.PutAsJsonAsync($"UpdateGoal", new UpdateGoalRequest(updatedGoal));

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}