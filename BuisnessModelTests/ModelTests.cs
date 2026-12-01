namespace BuisnessModelTests;
using BuisnessModel.model;

public class ModelTests
{
    [Fact]
    public void CreatePersonTest()
    {
        Person p = new Person("Hadrian", "Bloech", new DateOnly(2009, 05, 22));
        Person p2 = new Person("Hadrian", "bloech", new DateOnly(2009, 05, 22));
        
        Assert.NotNull(p);
        Assert.Equal("Hadrian", p.Firstname);
        Assert.Equal("bloech", p.Lastname);
        Assert.Equal(p.Lastname, p2.Lastname);
        Assert.Equal(new DateOnly(2009, 05, 22), p.DateOfBirth);
    }

    [Fact]
    public void CreatePersonRoleTest()
    {
        PersonRole teacher = new Teacher("POS-Teacher", new TeacherIdentifier("abc123"));
        PersonRole student = new Student("HIF-Student", new StudentIdentifier("abc123"));
        
        Assert.NotNull(teacher);
        Assert.Equal("POS-Teacher", teacher.RoleName);
        Teacher concreteTeacher = Assert.IsType<Teacher>(teacher);
        Assert.Equal("abc123", concreteTeacher.TeacherIdentifier.Identifier);
        
        Assert.NotNull(student);
        Assert.Equal("HIF-Student", student.RoleName);
        Student concreteStudent = Assert.IsType<Student>(student);
        Assert.Equal("abc123", concreteStudent.StudentIdentifier.Identifier);
    }

    [Fact]
    public void CreateEventTimeSlotTest()
    {
        EventTimeSlot slot = new EventTimeSlot("title", new TimeOnly(15, 30),  new TimeOnly(15, 45), "desc",  new DateOnly(2009, 05, 22));
        
        Assert.NotNull(slot);
        Assert.Equal("title", slot.SlotTitle);
        Assert.Equal("desc", slot.SlotDescription);
        Assert.Equal(new TimeOnly(15, 30), slot.From);
        Assert.Equal(new TimeOnly(15, 45), slot.To);
        Assert.Equal(new DateOnly(2009, 05, 22), slot.Day);
    }

    [Fact]
    public void CreateInformationEventTest()
    {
        Room r = new Room("C", "10", "desc","2", 30, 16);
        InformationEvent e = new InformationEvent(InformationEventType.GUIDED_TOUR, "title", "desc", r);
        
        Assert.NotNull(e);
        Assert.NotNull(e.Room);
        Assert.True(e.Room.Equals(new Room("C", "10", "desc","2", 30, 16)));
        Assert.Equal(InformationEventType.GUIDED_TOUR, e.EventType);
        Assert.Equal("title", e.Name);
        Assert.Equal("desc", e.Description);
    }
}