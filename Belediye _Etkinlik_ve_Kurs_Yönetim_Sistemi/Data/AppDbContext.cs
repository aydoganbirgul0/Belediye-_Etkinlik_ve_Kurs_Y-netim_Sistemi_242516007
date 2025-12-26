using Microsoft.EntityFrameworkCore;
using Belediye__Etkinlik_ve_Kurs_Yönetim_Sistemi.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Event> Events { get; set; } // Event tablosu
    public DbSet<User> Users { get; set; }
    public DbSet<EventRegistration> EventRegistrations { get; set; }
}
