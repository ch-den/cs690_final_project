namespace MusicSchool;


public class AvailableTimeSlotData{
    public TimeSlot TimeSlot { get;}
    public Room Room{ get;}
    public List<Teacher> Teachers { get;}
    public AvailableTimeSlotData(TimeSlot timeSlot, Room room, List<Teacher> teachers){
        TimeSlot = timeSlot;
        Room = room;
        Teachers = teachers;
    }

}