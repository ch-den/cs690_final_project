using System.Text.Json;
namespace MusicSchool;
public class Schedule{
    public List<ScheduledLesson> Lessons { get;} = new List<ScheduledLesson>();
    private string _scheduleFileName = "Schedule.txt";
    public Schedule(){
        }
    public void LoadLessons(){
        if (!File.Exists(_scheduleFileName)) return;
        string jsonString = File.ReadAllText(_scheduleFileName);
        if (!string.IsNullOrWhiteSpace(jsonString)){
            List<ScheduledLesson> loadedLessons = JsonSerializer.Deserialize<List<ScheduledLesson>>(jsonString);
            if (loadedLessons != null){
                Lessons.Clear();
                Lessons.AddRange(loadedLessons);
            }
        }
    }
    public void SaveLessons(){
        var options = new JsonSerializerOptions {WriteIndented = true};
        string jsonString = JsonSerializer.Serialize(Lessons, options);
        File.WriteAllText(_scheduleFileName, jsonString);
    }    
    
    public List<int> GetBusyRoomsID(DateOnly date, TimeSlot slot){
        List<int> busyRoomsIds = new List<int>();
        foreach (var lesson in Lessons){
        if (lesson.Date == date && lesson.TimeSlot == slot){
                busyRoomsIds.Add(lesson.RoomId);
            }
        }
        return busyRoomsIds;
    }
    public List<int> GetBusyTeacherIds(DateOnly date, TimeSlot slot){
        List<int> busyTeacherIds = new List<int>();
        foreach (var lesson in Lessons){
            if (lesson.Date == date && lesson.TimeSlot == slot && lesson.LessonStatus == LessonStatus.schedulled){
                busyTeacherIds.Add(lesson.TeacherId);
            }
        }
        return busyTeacherIds;
    }
    public bool HasStudentLesson(DateOnly date, TimeSlot slot, int studentId){
        foreach (var lesson in Lessons){
            if (lesson.Date == date && lesson.TimeSlot == slot && lesson.LessonStatus == LessonStatus.schedulled &&lesson.StudentId == studentId){
                return true;
            }
        }
        return false;
        }   
    public List<ScheduledLesson> GetDaySchedule(DateOnly date){
        List<ScheduledLesson> daySchedule = new List<ScheduledLesson>();
        foreach (var lesson in Lessons) {
            if (lesson.Date == date){
                daySchedule.Add(lesson);
            }
        }
        return daySchedule;
    }
    public ScheduledLesson? GetLessonForTeacher(DateOnly date, int teacherId, TimeSlot timeSlot){
        foreach(var lesson in Lessons){
            if(lesson.Date == date && lesson.TeacherId == teacherId && lesson.TimeSlot == timeSlot){
                return lesson;
            }
        }
        return null;
    }
    public void AddNewOne(DateOnly date, TimeSlot timeSlot, int studentId, int subjectId, int teacherId, int roomId){
        var newLesson = new ScheduledLesson(date, timeSlot, studentId, subjectId, teacherId, roomId, LessonStatus.schedulled);
        Lessons.Add(newLesson);
        SaveLessons();
    }
    public void ChangeStatusToCancelledAbsentTeacher(ScheduledLesson scheduledLesson){
        scheduledLesson.LessonStatus = LessonStatus.cancelledTeacherAbsent;
        SaveLessons();
    }
    public List<ScheduledLesson> GetLessonsForTeacher(DateOnly date, int teacherId){
        List<ScheduledLesson> lessonsForTeacher = new List<ScheduledLesson>();
        foreach(var lesson in Lessons){
            if(lesson.Date == date && lesson.TeacherId == teacherId){
                lessonsForTeacher.Add(lesson);
            }
        }
        return lessonsForTeacher;

    }
    public void ChangeStatusToCancelledNoPaymentDue(ScheduledLesson scheduledLesson){
        scheduledLesson.LessonStatus = LessonStatus.cancelledNoPaymentDue;
        SaveLessons();
    }
    public List<int> GetStudentIdsWhoHaveScheduledLessons(int month, int year){
        List<int> studentIdsWhoHaveScheduledLessons = new List<int>();
        foreach(var lesson in Lessons){
            if(lesson.Date.Month == month && lesson.Date.Year == year){
                studentIdsWhoHaveScheduledLessons.Add(lesson.StudentId);
            }   
        }
        return studentIdsWhoHaveScheduledLessons;
    }
}
    