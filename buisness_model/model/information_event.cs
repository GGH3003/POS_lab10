namespace BuisnessModel.model;

public class InformationEvent
{
    protected bool Equals(InformationEvent other)
    {
        return Name == other.Name && Description == other.Description && Room.Equals(other.Room);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((InformationEvent)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Description, Room);
    }

    public InformationEvent(InformationEventType eventType, string name, string description, Room room)
    {
        EventType = eventType;
        Name = name;
        Description = description;
        Room = room;
    }

    public InformationEvent()
    {
    }

    public int Id { get; set; }
    public InformationEventType EventType { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Room Room { get; set; }
    public HashSet<EventTimeSlot> Slots { get; set; } = new HashSet<EventTimeSlot>();
    public HashSet<Student> Students { get; set; } = new HashSet<Student>();
    public HashSet<Teacher> Teachers { get; set; } = new HashSet<Teacher>();
}
