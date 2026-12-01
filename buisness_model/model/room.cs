namespace BuisnessModel.model;

public record Room
{
    private sealed class RoomEqualityComparer : IEqualityComparer<Room>
    {
        public bool Equals(Room? x, Room? y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x is null) return false;
            if (y is null) return false;
            if (x.GetType() != y.GetType()) return false;
            return x.Building == y.Building && x.RoomNo == y.RoomNo && x.Description == y.Description && x.Level == y.Level && x.NumberOfDesks == y.NumberOfDesks && x.NumberOfSeats == y.NumberOfSeats;
        }

        public int GetHashCode(Room obj)
        {
            return HashCode.Combine(obj.Building, obj.RoomNo, obj.Description, obj.Level, obj.NumberOfDesks, obj.NumberOfSeats);
        }
    }

    public static IEqualityComparer<Room> RoomComparer { get; } = new RoomEqualityComparer();

    public int Id { get; set; }
    public string Building { get; set; }
    public string RoomNo { get; set; }
    public string Description { get; set; }
    public string Level { get; set; }
    public int NumberOfDesks { get; set; }
    public int NumberOfSeats { get; set; }
    public string RoomNumber => $"{Building}.{Level}.{RoomNo}";

    public Room() { }

    public Room(
        string building,
        string roomNo,
        string description,
        string level,
        int numberOfDesks,
        int numberOfSeats
    )
    {
        Building = building;
        RoomNo = roomNo;
        Description = description;
        Level = level;
        NumberOfDesks = numberOfDesks;
        NumberOfSeats = numberOfSeats;
    }
}
