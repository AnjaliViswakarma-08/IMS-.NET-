using IMS.Data;
using IMS.Interfaces;
using IMS.Models;
using Microsoft.EntityFrameworkCore;

namespace IMS.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public UserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<User>> GetAllAsync(CancellationToken cancellationToken) =>
        _dbContext.Users.AsNoTracking().OrderBy(user => user.UserId).ToListAsync(cancellationToken);

    public Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken) =>
        _dbContext.Users.FirstOrDefaultAsync(user => user.UserId == userId, cancellationToken);

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken) =>
        _dbContext.Users.FirstOrDefaultAsync(user => user.Email.ToLower() == email.ToLower(), cancellationToken);

    public Task<bool> EmailExistsAsync(string email, int? excludeUserId, CancellationToken cancellationToken) =>
        _dbContext.Users.AnyAsync(user =>
            user.Email.ToLower() == email.ToLower() && (!excludeUserId.HasValue || user.UserId != excludeUserId.Value),
            cancellationToken);

    public Task AddAsync(User user, CancellationToken cancellationToken) => _dbContext.Users.AddAsync(user, cancellationToken).AsTask();

    public void Update(User user) => _dbContext.Users.Update(user);

    public void Remove(User user) => _dbContext.Users.Remove(user);
}
