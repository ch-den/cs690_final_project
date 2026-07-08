namespace MusicSchool.Test;
using MusicSchool;
public class TimeSlotExtensionsTest{
    [Fact]
    public void TimeSlotExtensionsTestMain(){
        TimeSlot timeSlot = TimeSlot.slot09;
        string result = timeSlot.ToTimeString();
        Assert.Equal("09:00-09:59",result);
    }
}