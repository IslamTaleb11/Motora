using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

public sealed class UserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(List<UserListModel> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search)
    {
        var query = _db.Users
            .AsNoTracking()
            .Select(user => new UserListModel
            {
                UserId = user.Id,
                FirstName = user.Person.FirstName,
                LastName = user.Person.LastName,
                Email = user.Email,
                PhoneNumber = user.Person.Phone,
                EmailVerifiedAt = user.EmailVerifiedAt,
                IsEmployee = user.Employee != null
            });

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(user =>
                (user.FirstName + " " + user.LastName).Contains(term) ||
                user.FirstName.Contains(term) ||
                user.LastName.Contains(term) ||
                user.Email.Contains(term) ||
                user.PhoneNumber.Contains(term));
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(user => user.UserId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }
}
