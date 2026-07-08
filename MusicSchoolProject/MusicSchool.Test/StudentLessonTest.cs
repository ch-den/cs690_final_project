namespace MusicSchool.Test;
using MusicSchool;
public class StudentLessonTest{
    [Fact]
    public void StudentLessonConstructorTest(){
        DateOnly date = new DateOnly(2026,06,30);
        ScheduledLesson scheduledLesson = new ScheduledLesson(date, TimeSlot.slot09,1,2,3,4,LessonStatus.schedulled);
        Assert.Equal(date, scheduledLesson.Date);
        Assert.Equal(TimeSlot.slot09, scheduledLesson.TimeSlot);
        Assert.Equal(1, scheduledLesson.StudentId);
        Assert.Equal(2, scheduledLesson.SubjectId);
        Assert.Equal(3, scheduledLesson.TeacherId);
        Assert.Equal(4, scheduledLesson.RoomId);
        Assert.Equal(LessonStatus.schedulled, scheduledLesson.LessonStatus);
    }
}
        