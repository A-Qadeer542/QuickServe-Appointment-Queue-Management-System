using Microsoft.EntityFrameworkCore;
using QuickServe.Api.Entities;

namespace QuickServe.Api.Data;

public class DatabaseInitializer
{
    private readonly QuickServeDbContext _context;

    public DatabaseInitializer(QuickServeDbContext context)
    {
        _context = context;
    }

    public async Task InitializeAsync()
    {
        await _context.Database.MigrateAsync();

        if (await _context.Businesses.AnyAsync())
        {
            return;
        }

        _context.Businesses.Add(new Business { Name = "QuickServe" });
        await _context.SaveChangesAsync();
    }
}

