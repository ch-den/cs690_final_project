namespace MusicSchool.Test;
using MusicSchool;
using System.Text.Json;
public class ScheduleTest{
    [Fact]
    public void ScheduleConstructorTest(){
        Schedule schedule = new Schedule();
        Assert.NotNull(schedule);
    }
    [Fact]
    public void ScheduleLoadLessonTest(){
        string _scheduleFileName = "Schedule.txt";
        try{
            List<ScheduledLesson> scheduledlessonList = new List<ScheduledLesson>();
            DateOnly date = new DateOnly(2026,06,30);
            ScheduledLesson scheduledLesson = new ScheduledLesson(date, TimeSlot.slot09,1,2,3,4,LessonStatus.schedulled);
            scheduledlessonList.Add(scheduledLesson);
            var options = new JsonSerializerOptions {WriteIndented = true};
            string jsonString = JsonSerializer.Serialize(scheduledlessonList, options);
            File.WriteAllText(_scheduleFileName, jsonString);
            Schedule schedule = new Schedule();
            schedule.LoadLessons();
            Assert.Equal(scheduledLesson.Date,schedule.Lessons[0].Date);
            Assert.Equal(scheduledLesson.TimeSlot,schedule.Lessons[0].TimeSlot);
            Assert.Equal(scheduledLesson.StudentId,schedule.Lessons[0].StudentId);
            Assert.Equal(scheduledLesson.SubjectId,schedule.Lessons[0].SubjectId);
            Assert.Equal(scheduledLesson.TeacherId,schedule.Lessons[0].TeacherId);
            Assert.Equal(scheduledLesson.RoomId,schedule.Lessons[0].RoomId);
            Assert.Equal(scheduledLesson.LessonStatus,schedule.Lessons[0].LessonStatus);
        }
        finally {
            if (File.Exists(_scheduleFileName)) {
                File.Delete(_scheduleFileName);
            }
        }
    }
    [Fact]
    public void ScheduleSaveLessonTest(){
        string _scheduleFileName = "Schedule.txt";
        try{
            Schedule schedule = new Schedule();
            DateOnly date = new DateOnly(2026,06,30);
            ScheduledLesson scheduledLesson = new ScheduledLesson(date, TimeSlot.slot09,1,2,3,4,LessonStatus.schedulled);
            schedule.Lessons.Add(scheduledLesson);
            schedule.SaveLessons();
            if (!File.Exists(_scheduleFileName)) return;
            string jsonString = File.ReadAllText(_scheduleFileName);
            List<ScheduledLesson>? loadedLessons = JsonSerializer.Deserialize<List<ScheduledLesson>>(jsonString);
            Assert.NotNull(loadedLessons);
            Assert.Equal(scheduledLesson.Date,loadedLessons[0].Date);
            Assert.Equal(scheduledLesson.TimeSlot,loadedLessons[0].TimeSlot);
            Assert.Equal(scheduledLesson.StudentId,loadedLessons[0].StudentId);
            Assert.Equal(scheduledLesson.SubjectId,loadedLessons[0].SubjectId);
            Assert.Equal(scheduledLesson.TeacherId,loadedLessons[0].TeacherId);
            Assert.Equal(scheduledLesson.RoomId,loadedLessons[0].RoomId);
            Assert.Equal(scheduledLesson.LessonStatus,loadedLessons[0].LessonStatus);
        }
        finally {
            if (File.Exists(_scheduleFileName)) {
                File.Delete(_scheduleFileName);
            }
        }
    }
    [Fact]
    public void ScheduleGetBusyRoomsIDTest(){
        Schedule schedule = new Schedule();
        DateOnly date = new DateOnly(2026,06,30);
        ScheduledLesson scheduledLesson = new ScheduledLesson(date, TimeSlot.slot09,1,2,3,4,LessonStatus.schedulled);
        schedule.Lessons.Add(scheduledLesson);
        List<int> busyRooms = schedule.GetBusyRoomsID(date,TimeSlot.slot09);
        Assert.Equal(scheduledLesson.RoomId, busyRooms[0]);
    }
    [Fact]
    public void ScheduleGetBusyTeacherIdsTest(){
        Schedule schedule = new Schedule();
        DateOnly date = new DateOnly(2026,06,30);
        ScheduledLesson scheduledLesson = new ScheduledLesson(date, TimeSlot.slot09,1,2,3,4,LessonStatus.schedulled);
        schedule.Lessons.Add(scheduledLesson);
        List<int> busyTeacherIds = schedule.GetBusyTeacherIds(date, TimeSlot.slot09);
        Assert.Equal(scheduledLesson.TeacherId,busyTeacherIds[0]);
    }
    [Fact]
    public void ScheduleHasStudentLessonTest(){
        Schedule schedule = new Schedule();
        DateOnly date = new DateOnly(2026,06,30);
        ScheduledLesson scheduledLesson = new ScheduledLesson(date, TimeSlot.slot09,1,2,3,4,LessonStatus.schedulled);
        schedule.Lessons.Add(scheduledLesson);
        bool hasStudentLesson1 = schedule.HasStudentLesson(date, TimeSlot.slot09,1);
        bool hasStudentLesson2 = schedule.HasStudentLesson(date, TimeSlot.slot09,2);
        Assert.True(hasStudentLesson1);
        Assert.False(hasStudentLesson2);
    }
    [Fact]
    public void ScheduleGetLessonForTeacherTest(){
        Schedule schedule = new Schedule();
        DateOnly date = new DateOnly(2026,06,30);
        ScheduledLesson scheduledLesson = new ScheduledLesson(date, TimeSlot.slot09,1,2,3,4,LessonStatus.schedulled);
        schedule.Lessons.Add(scheduledLesson);
        ScheduledLesson? scheduledLessonResult = schedule.GetLessonForTeacher(date,3,TimeSlot.slot09);
        Assert.NotNull(scheduledLesson);
        Assert.Equal(scheduledLesson, scheduledLessonResult);
    }


}