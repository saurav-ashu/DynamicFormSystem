using DynamicFormSystem.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace DynamicFormSystem.Api.Services;

public interface IOptionsSourceResolver
{
    string SourceKey { get; }
    Task<List<string>> ResolveAsync();
}

public class UsersOptionsSourceResolver : IOptionsSourceResolver
{
    private readonly AppDbContext _context;
    public UsersOptionsSourceResolver(AppDbContext context) => _context = context;
    public string SourceKey => "users";

    public async Task<List<string>> ResolveAsync() =>
        await _context.Users.OrderBy(u => u.Username).Select(u => u.Username).ToListAsync();
}