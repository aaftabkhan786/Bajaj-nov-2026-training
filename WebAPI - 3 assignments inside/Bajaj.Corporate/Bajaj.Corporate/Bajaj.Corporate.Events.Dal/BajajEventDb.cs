
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Dal;

public class BajajEventDb : DbContext
{
    public BajajEventDb()
    {
    }

    public BajajEventDb(DbContextOptions<BajajEventDb> options)
        : base(options)
    {
    }

    // Existing entities
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }

    // Organization entities
    public DbSet<Organization> Organizations { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Employee> Employees { get; set; }

    // Event management entities
    public DbSet<EventCategory> EventCategories { get; set; }
    public DbSet<Venue> Venues { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<EventSession> EventSessions { get; set; }
    public DbSet<EventRegistration> EventRegistrations { get; set; }
    public DbSet<EventFeedback> EventFeedbacks { get; set; }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        string connectionString =
            "Server=(localdb)\\MSSQLLocalDB;Database=BajajEventDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(connectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Role - User (One-to-Many)
        modelBuilder.Entity<User>()
            .HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // 2. User - Employee (One-to-One)
        modelBuilder.Entity<User>()
            .HasOne(u => u.Employee)
            .WithOne(e => e.User)
            .HasForeignKey<Employee>(e => e.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // 3. Organization - Department (One-to-Many)
        modelBuilder.Entity<Department>()
            .HasOne(d => d.Organization)
            .WithMany(o => o.Departments)
            .HasForeignKey(d => d.OrganizationId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // 4. Organization - Employee (One-to-Many)
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Organization)
            .WithMany(o => o.Employees)
            .HasForeignKey(e => e.OrganizationId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // 5. Department - Employee (One-to-Many)
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // 6. Organization - EventCategory (One-to-Many)
        modelBuilder.Entity<EventCategory>()
            .HasOne(ec => ec.Organization)
            .WithMany(o => o.EventCategories)
            .HasForeignKey(ec => ec.OrganizationId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // 7. Organization - Venue (One-to-Many)
        modelBuilder.Entity<Venue>()
            .HasOne(v => v.Organization)
            .WithMany(o => o.Venues)
            .HasForeignKey(v => v.OrganizationId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // 8. Organization - Event (One-to-Many)
        modelBuilder.Entity<Event>()
            .HasOne(e => e.Organization)
            .WithMany(o => o.Events)
            .HasForeignKey(e => e.OrganizationId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // 9. EventCategory - Event (One-to-Many)
        modelBuilder.Entity<Event>()
            .HasOne(e => e.EventCategory)
            .WithMany(ec => ec.Events)
            .HasForeignKey(e => e.EventCategoryId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // 10. Venue - Event (One-to-Many)
        modelBuilder.Entity<Event>()
            .HasOne(e => e.Venue)
            .WithMany(v => v.Events)
            .HasForeignKey(e => e.VenueId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // 11. Employee - Event (Organizer) (One-to-Many)
        modelBuilder.Entity<Event>()
            .HasOne(e => e.Organizer)
            .WithMany(emp => emp.OrganizedEvents)
            .HasForeignKey(e => e.OrganizerId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // 12. Event - EventSession (One-to-Many)
        modelBuilder.Entity<EventSession>()
            .HasOne(es => es.Event)
            .WithMany(e => e.EventSessions)
            .HasForeignKey(es => es.EventId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // 13. Event - EventRegistration (One-to-Many)
        modelBuilder.Entity<EventRegistration>()
            .HasOne(er => er.Event)
            .WithMany(e => e.EventRegistrations)
            .HasForeignKey(er => er.EventId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // 14. Employee - EventRegistration (One-to-Many)
        modelBuilder.Entity<EventRegistration>()
            .HasOne(er => er.Employee)
            .WithMany(emp => emp.EventRegistrations)
            .HasForeignKey(er => er.EmployeeId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // 15. Event - EventFeedback (One-to-Many)
        modelBuilder.Entity<EventFeedback>()
            .HasOne(ef => ef.Event)
            .WithMany(e => e.EventFeedbacks)
            .HasForeignKey(ef => ef.EventId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // 16. Employee - EventFeedback (One-to-Many)
        modelBuilder.Entity<EventFeedback>()
            .HasOne(ef => ef.Employee)
            .WithMany(emp => emp.EventFeedbacks)
            .HasForeignKey(ef => ef.EmployeeId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);


        // UNIQUE CONSTRAINTS

        modelBuilder.Entity<Organization>()
            .HasIndex(o => o.Domain)
            .IsUnique();

        modelBuilder.Entity<Department>()
            .HasIndex(d => new { d.OrganizationId, d.Name })
            .IsUnique();

        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.EmployeeCode)
            .IsUnique();

        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.Email)
            .IsUnique();

        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.UserId)
            .IsUnique();

        modelBuilder.Entity<EventRegistration>()
            .HasIndex(er => er.QrCodeToken)
            .IsUnique();

        // One feedback per employee per event
        modelBuilder.Entity<EventFeedback>()
            .HasIndex(ef => new { ef.EventId, ef.EmployeeId })
            .IsUnique();


        // ENUM CONVERSIONS

        modelBuilder.Entity<Venue>()
            .Property(v => v.LocationType)
            .HasConversion<string>()
            .HasMaxLength(20);

        modelBuilder.Entity<Event>()
            .Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        modelBuilder.Entity<EventRegistration>()
            .Property(er => er.Status)
            .HasConversion<string>()
            .HasMaxLength(20);
    }
}
