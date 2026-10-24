using System.Text.Json;
using static Achiever.Shared.Goals.Endpoints.CreateGoalRequestModel;
using static Achiever.Shared.Goals.Endpoints.GetGoalByIdRequestModel;

namespace Achiever.Tests.Integration.Goals
{
    public static class GoalApi
    {
        public static async Task<Guid> CreateGoalAsync(this HttpClient client, string title, params string[] subTaskTitles)
        {
            var goal = new Goal
            {
                Title = title,
                SubTasks = subTaskTitles.Select(x => new SubTask { Title = x, Status = "New" }).ToList()
            };

            var response = await client.PostAsJsonAsync("CreateGoal", new CreateGoalRequest(goal));
            response.EnsureSuccessStatusCode();
            var created = await response.Content.ReadFromJsonAsync<CreateGoalResponse>();
            return created!.Id;
        }

        public static Task<HttpResponseMessage> GetGoalByIdAsync(this HttpClient client, Guid id) =>
            client.GetAsync($"GetGoalById?request={JsonSerializer.Serialize(new GetGoalByIdRequest(id))}");

        public static async Task<Goal> GetGoalAsync(this HttpClient client, Guid id)
        {
            var response = await client.GetGoalByIdAsync(id);
            response.EnsureSuccessStatusCode();
            var body = await response.Content.ReadFromJsonAsync<GetGoalByIdResponse>();
            return body!.Goal;
        }
    }
}
