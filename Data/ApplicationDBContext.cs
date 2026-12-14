using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using aspnetWebApp.Models;
using aspnetWebApp.Pages;
using System.Text.Json;

namespace aspnetWebApp.Data;

public class ApplicationDBContext : IdentityDbContext<ApplicationUser>
{

    public ApplicationDBContext (
        DbContextOptions<ApplicationDBContext> options) : base(options)
    {
        
    }

    public DbSet<Student> Students {get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Student>()
            .Property(student => student.Technologies)
            .HasConversion(
                technologies => JsonSerializer.Serialize(
                    technologies,
                    (JsonSerializerOptions?)null 
                ),
                technologies => JsonSerializer.Deserialize<string[]>(
                    technologies,
                    (JsonSerializerOptions?)null 
                ) ?? Array.Empty<string>()
            );
        builder.Entity<Student>()
        .HasOne(student => student.User)
        .WithMany()
        .HasForeignKey(student => student.UserId)
        .OnDelete(DeleteBehavior.Cascade);
    }
    
}