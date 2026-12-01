using BuisnessModel.infrastructure;
using BuisnessModel.model;
using Microsoft.EntityFrameworkCore;

namespace BuisnessModelTests;

using BuisnessModel;

public class DbTest : IDisposable
{
    private readonly BuisnessDbContext _context;

    public DbTest()
    {
        var options = new DbContextOptionsBuilder<BuisnessDbContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;
        _context = new BuisnessDbContext(options);
        _context.Database.OpenConnection();
        _context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _context.Database.CloseConnection();
        _context.Dispose();
    }

    [Fact]
    public void RelationShipTest()
    {
        Person p1 = new Person("hadrian", "bloech", new DateOnly(2009, 05, 22));
        Person p2 = new Person("gerd", "krislaty", new DateOnly(2009, 01, 11));
        Person p3 = new Person("johanna", "niklas", new DateOnly(2009, 01, 11));

        PersonRole pos = new Teacher("pos", new TeacherIdentifier("abcd"));
        PersonRole dbi = new Teacher("dbi", new TeacherIdentifier("defg"));
        PersonRole hif = new Student("hif", new StudentIdentifier("abcd"));
        
        EventTimeSlot slot = new EventTimeSlot("title", new TimeOnly(15, 30),  new TimeOnly(15, 45), "desc",  new DateOnly(2009, 05, 22));
        
        Room r = new Room("C", "10", "desc","2", 30, 16);
        InformationEvent informationEvent = new InformationEvent(InformationEventType.GUIDED_TOUR, "title", "desc", r);
        
        p1.Role = hif;
        p2.Role = pos;
        p3.Role = dbi;

        slot.Students.Add((Student) hif);
        slot.Teachers.Add((Teacher) dbi);
        slot.Teachers.Add((Teacher) pos);
        
        informationEvent.Students.Add((Student) hif);
        informationEvent.Teachers.Add((Teacher) dbi);
        informationEvent.Teachers.Add((Teacher) pos);
        informationEvent.Slots.Add(slot);
        
        _context.AddRange(p1, p2, p3, informationEvent);
        _context.SaveChanges();
        _context.ChangeTracker.Clear();
        
        var loadedData = _context.Set<InformationEvent>()
            .Include(p => p.Students).ThenInclude(p => p.Person)
            .Include(p => p.Teachers).ThenInclude(p => p.Person)
            .Include(p => p.Slots).ThenInclude(p => p.Students).ThenInclude(p => p.Person)
            .Include(p => p.Slots).ThenInclude(p => p.Teachers).ThenInclude(p => p.Person)
            .Include(r => r.Room)
            .AsSplitQuery()
            .Single();
        
        Assert.Equal(1, loadedData.Students.Count);
        Assert.Equal(2, loadedData.Teachers.Count);
        Assert.Equal(1, loadedData.Slots.Count);
        Assert.Equal(1, loadedData.Slots.First().Students.Count);
        Assert.Equal(2, loadedData.Slots.First().Teachers.Count);
        Assert.NotNull(loadedData.Room);

        Assert.Equal("abcd", loadedData.Teachers.Single(n => n.Person.Firstname == "gerd").TeacherIdentifier.Identifier);
        Assert.Equal("defg", loadedData.Teachers.Single(n => n.Person.Firstname == "johanna").TeacherIdentifier.Identifier);
        Assert.Equal("abcd", loadedData.Students.Single(n => n.Person.Firstname == "hadrian").StudentIdentifier.Identifier);
        
        Assert.True(loadedData.Students.Single(n => n.Person.Firstname == "hadrian").Person.Equals(p1));
        Assert.True(loadedData.Teachers.Single(n => n.Person.Firstname == "gerd").Person.Equals(p2));
        Assert.True(loadedData.Teachers.Single(n => n.Person.Firstname == "johanna").Person.Equals(p3));
        
        Assert.True(loadedData.Slots.First().Equals(slot));
        Assert.True(loadedData.Equals(informationEvent));
        Assert.True(loadedData.Room.Equals(r));
    }
}