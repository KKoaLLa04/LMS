using LMS.Application.Common.Interfaces;
using LMS.Infrastructure.Persistence;

namespace LMS.Infrastructure.Repositories;

public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
