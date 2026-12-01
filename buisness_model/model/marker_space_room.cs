namespace BuisnessModel.model;

public record MarkerSpaceRoom : Room
{
    public MarkerSpaceRoom() { }

    public MarkerSpaceRoom(
        string building,
        string roomNo,
        string description,
        string level,
        int numberOfDesks,
        int numberOfSeats,
        string specialEquipment
    )
        : base(building, roomNo, description, level, numberOfDesks, numberOfSeats)
    {
        SpecialEquipment = specialEquipment;
    }

    string SpecialEquipment { get; set; }
}
