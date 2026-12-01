using BuisnessModel.model;

namespace BuisnessModel.infrastructure;

using Microsoft.EntityFrameworkCore;

public class BuisnessDbContext : DbContext
{
    public DbSet<Person> Persons => Set<Person>();
    public DbSet<PersonRole> PersonRoles => Set<PersonRole>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<EventTimeSlot> EventTimeSlots => Set<EventTimeSlot>();
    public DbSet<InformationEvent> InformationEvents => Set<InformationEvent>();
    public DbSet<Room> Rooms => Set<Room>();
    public BuisnessDbContext(DbContextOptions<BuisnessDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>(e =>
        {
            e.HasKey(p => p.Id);
            e.HasOne(p => p.Role)
                .WithOne(pr => pr.Person)
                .HasForeignKey<PersonRole>(pr => pr.PersonId);
            e.Property(p => p.Firstname).IsRequired();
            e.Property(p => p.Lastname).IsRequired();
            e.Property(p => p.DateOfBirth).IsRequired();
        });

        modelBuilder.Entity<PersonRole>(e =>
        {
            e.HasKey(pr => pr.Id);
            e.HasDiscriminator<string>("PersonRoleType")
                .HasValue<Student>("Student")
                .HasValue<Teacher>("Teacher");
        });
        
        modelBuilder.Entity<Teacher>(e =>
        {
            e.Property(t => t.TeacherIdentifier)
                .HasConversion(
                    ti => ti.Identifier,
                    value => new TeacherIdentifier(value));

            e.HasIndex(t => t.TeacherIdentifier).IsUnique();
        });
        
        modelBuilder.Entity<Student>(e =>
        {
            e.Property(s => s.StudentIdentifier)
                .HasConversion(
                    si => si.Identifier,
                    value => new StudentIdentifier(value));

            e.HasIndex(s => s.StudentIdentifier).IsUnique();
        });

        modelBuilder.Entity<InformationEvent>(e =>
        {
            e.HasKey(i => i.Id);
            e.HasMany(i => i.Students)
                .WithOne()
                .HasForeignKey("InformationEventStudentsId");
            e.HasMany(i => i.Teachers)
                .WithOne()
                .HasForeignKey("InformationEventTeachersId");
            e.Property(et => et.EventType).HasConversion<string>(v => v.ToString(), v => (InformationEventType)Enum.Parse(typeof(InformationEventType), v));
            e.Property(et => et.EventType).IsRequired();
            e.Property(et => et.Name).IsRequired();
            
            e.HasOne(i => i.Room)
                .WithMany()
                .HasForeignKey("RoomId");
            
            e.HasMany(i => i.Slots)
                .WithOne()
                .HasForeignKey("InformationEventId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        modelBuilder.Entity<Room>(e =>
        {
            e.ToTable("Rooms");
            e.HasKey(r => r.Id);

            e.HasDiscriminator<string>("RoomType")
                .HasValue<Room>("Room")
                .HasValue<MarkerSpaceRoom>("MakerSpaceRoom")
                .HasValue<PresentationRoom>("PresentationRoom")
                .HasValue<MeetingPoint>("Meetingpoint");

            e.Property(r => r.Building).IsRequired();
            e.Property(r => r.Level).IsRequired();
            e.Property(r => r.RoomNo).IsRequired();
            e.Property(r => r.NumberOfDesks).IsRequired();
            e.Property(r => r.NumberOfSeats).IsRequired();
        });
        
        modelBuilder.Entity<EventTimeSlot>(e =>
        {
            e.HasKey(et => et.Id);
            e.HasMany(et => et.Students)
                .WithOne()
                .HasForeignKey("EventTimeSlotRoomsId");
            e.HasMany(et => et.Teachers)
                .WithOne()
                .HasForeignKey("EventTimeSlotTeachersId");
            e.Property(et => et.Day).IsRequired();
            e.Property(et => et.To).IsRequired();
            e.Property(et => et.From).IsRequired();
        });
    }
}
