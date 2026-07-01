namespace MusicSchool;
public class ScheduledLesson{
    public DateOnly Date { get; init; }
    public TimeSlot TimeSlot { get; init; }
    public int StudentId { get;init; }
    public int SubjectId { get;init; }
    public int TeacherId { get;init; }
    public int RoomId { get;init; }
    public LessonStatus LessonStatus { get;set; }
    public ScheduledLesson(DateOnly date, TimeSlot timeSlot, int studentId, int subjectId, int teacherId, int roomId, LessonStatus lessonStatus){
        Date = date;
        TimeSlot = timeSlot;
        StudentId = studentId;
        SubjectId = subjectId;
        TeacherId = teacherId;
        RoomId = roomId;
        LessonStatus = lessonStatus;
    }
    public void ChangesStatus(LessonStatus lessonStatus){
        LessonStatus = lessonStatus;
    }
}