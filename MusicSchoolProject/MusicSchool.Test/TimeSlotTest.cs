namespace MusicSchool.Test;
using MusicSchool;
public class TimeSlotTest{
    [Fact]
    public void TimeSlotTestMain(){
        Assert.Equal(0, (int)TimeSlot.slot08);
        Assert.Equal(1, (int)TimeSlot.slot09);
        Assert.Equal(2, (int)TimeSlot.slot10);
        Assert.Equal(3, (int)TimeSlot.slot11);
        Assert.Equal(4, (int)TimeSlot.slot12);
        Assert.Equal(5, (int)TimeSlot.slot13);
        Assert.Equal(6, (int)TimeSlot.slot14);
        Assert.Equal(7, (int)TimeSlot.slot15);
        Assert.Equal(8, (int)TimeSlot.slot16);
        Assert.Equal(9, (int)TimeSlot.slot17);
        Assert.Equal(10, (int)TimeSlot.slot18);
        Assert.Equal(11, (int)TimeSlot.slot19);
        Assert.Equal(12, (int)TimeSlot.slot20);
        Assert.Equal(13, (int)TimeSlot.slot21);
    }
}