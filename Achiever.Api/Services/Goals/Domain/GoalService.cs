using Achiever.Infrastructure.Database;
using Achiever.Services.Goals.Entities;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading;

namespace Achiever.Services.Goals.Domain
{
    public class GoalService : IGoalReadRepository, IGoalWriteRepository
    {
        private readonly AppDbContext _context;
        private readonly IAccountContext _account;
        private readonly ILogger<GoalService> _logger;

        public GoalService(AppDbContext context, IAccountContext account, ILogger<GoalService> logger)
        {
            _context = context;
            _account = account;
            _logger = logger;
        }

        public async Task AddGoalAsync(GoalEntity goal, CancellationToken cancellationToken)
        {
            _context.Goals.Add(goal);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task AddSubTaskAsync(SubTaskEntity subTask, CancellationToken cancellationToken)
        {
            _context.SubTasks.Add(subTask);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> DeleteGoalAsync(Guid id, CancellationToken cancellationToken)
        {
            var goal = await _context.Goals
                .FirstOrDefaultAsync(x => x.Id == id && x.AccountId == _account.AccountId, cancellationToken);
            if (goal == null)
            {
                return false;
            }

            _context.Goals.Remove(goal);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> DeleteSubTaskAsync(Guid id, CancellationToken cancellationToken)
        {
            var subTask = await _context.SubTasks
                .FirstOrDefaultAsync(x => x.Id == id && x.Goal!.AccountId == _account.AccountId, cancellationToken);
            if (subTask == null)
            {
                return false;
            }

            _context.SubTasks.Remove(subTask);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<IEnumerable<GoalEntity>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Goals
                .Where(x => x.AccountId == _account.AccountId)
                .Include(x => x.SubTasks)
                .ToListAsync(cancellationToken);
        }

        public async Task<GoalEntity> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Goals
                .Where(x => x.AccountId == _account.AccountId)
                .Include(x => x.SubTasks)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<SubTaskEntity>> GetSubTasksByGoalIdAsync(Guid goalId, CancellationToken cancellationToken)
        {
            return await _context.SubTasks
                .Where(st => st.GoalId == goalId)
                .ToListAsync(cancellationToken);
        }

        public async Task UpdateGoalAsync(GoalEntity goal, CancellationToken cancellationToken)
        {
            _context.Goals.Update(goal);
            _context.SubTasks.UpdateRange(goal.SubTasks);
            int count = await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Updated {Count} entities", count);
        }

        public async Task UpdateSubTaskAsync(SubTaskEntity subTask, CancellationToken cancellationToken)
        {
            _context.SubTasks.Update(subTask);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}