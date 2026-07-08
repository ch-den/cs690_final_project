namespace MusicSchool.Test;
using MusicSchool;

public class AvailableTimeSlotDataTests{
    [Fact]
    public void AvailableTimeSlotDataTest(){
        TimeSlot timeSlot = TimeSlot.slot09;
        Room room = new Room(1,"Room1");
        List<Teacher> teachers = new List<Teacher>();
        Teacher teacher1 = new Teacher(1, "Teacher #1");
        Teacher teacher2 = new Teacher(2, "Teacher #2");
        teachers.Add(teacher1);
        teachers.Add(teacher2);
        AvailableTimeSlotData availableTimeSlotData = 
            new AvailableTimeSlotData (timeSlot, room, teachers);
        Assert.Equal(timeSlot, availableTimeSlotData.TimeSlot);
        Assert.Equal(room, availableTimeSlotData.Room);
        Assert.Equal(teacher1, availableTimeSlotData.Teachers[0]);
        Assert.Equal(teacher2, availableTimeSlotData.Teachers[1]);
    }
}
