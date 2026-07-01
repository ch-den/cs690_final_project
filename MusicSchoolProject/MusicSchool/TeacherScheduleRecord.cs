namespace MusicSchool;
public class TeacherScheduleRecord{
    public DateOnly Date { get;init; }
    public TimeSlot TimeSlot { get;init; }
    public int TeacherId { get;init; }
    public bool IsWorked{ get;set; }
    public TeacherScheduleRecord(DateOnly date, TimeSlot timeSlot, int teacherId, bool isWorked ){
        Date = date;
        TimeSlot = timeSlot;
        TeacherId = teacherId;
        IsWorked = isWorked;
    }
    public void MarkIsNotWorked (){
        IsWorked = false;
    }
}