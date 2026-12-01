namespace BuisnessModel.model;

public class EventTimeSlot
{
    protected bool Equals(EventTimeSlot other)
    {
        return SlotTitle == other.SlotTitle && SlotDescription == other.SlotDescription && Day.Equals(other.Day) && From.Equals(other.From) && To.Equals(other.To);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((EventTimeSlot)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(SlotTitle, SlotDescription, Day, From, To);
    }

    public int Id { get; set; }
    public string SlotTitle { get; set; }
    public string SlotDescription { get; set; }
    public DateOnly Day { get; set; }
    public TimeOnly From { get; set; }
    public TimeOnly To { get; set; }
    public HashSet<Student> Students { get; set; } = new HashSet<Student>();
    public HashSet<Teacher> Teachers { get; set; } = new HashSet<Teacher>();
    
    public EventTimeSlot()
    {
    }

    public EventTimeSlot(string slotTitle, TimeOnly from, TimeOnly to, string slotDescription, DateOnly day)
    {
        SlotTitle = slotTitle;
        SlotDescription = slotDescription;
        From = from;
        To = to;
        Day = day;
    }
}
