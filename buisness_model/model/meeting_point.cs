namespace BuisnessModel.model;

public record MeetingPoint : Room
{
    public int AvgDailyVisitors { get; set; }
}
