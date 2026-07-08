using System.Text.Json;
namespace MusicSchool;
public class TeacherSchedule{
    public List<TeacherScheduleRecord> ScheduleTable { get;} = new List<TeacherScheduleRecord>();
    private string _scheduleTableFileName = "TeacherSchedule.txt";
    public TeacherSchedule(){
        }
    public void LoadScheduleTable(){
        if (!File.Exists(_scheduleTableFileName)) return;
        string jsonString = File.ReadAllText(_scheduleTableFileName);
        if (!string.IsNullOrWhiteSpace(jsonString)){
            List<TeacherScheduleRecord> loadedScheduleTable = JsonSerializer.Deserialize<List<TeacherScheduleRecord>>(jsonString);
            if (loadedScheduleTable != null){
                ScheduleTable.Clear();
                ScheduleTable.AddRange(loadedScheduleTable);
            }
        }
    }
    public void SaveScheduleTable(){
        var options = new JsonSerializerOptions {WriteIndented = true};
        string jsonString = JsonSerializer.Serialize(ScheduleTable, options);
        File.WriteAllText(_scheduleTableFileName, jsonString);
    }    
    public List<int> GetAvailableTeacherIds(DateOnly date, TimeSlot timeSlot){
        List<int> availableTeacherIds = new List<int>();
        foreach (var record in ScheduleTable){
            if (record.Date == date && record.TimeSlot == timeSlot && record.IsWorked){
                availableTeacherIds.Add(record.TeacherId);
            }
        }
        return availableTeacherIds;
    }
    public bool IsWorkTimeAlreadyRegistered(int teacherId, DateOnly date, TimeSlot timeSlot){
        foreach (var teacherScheduleRecord in ScheduleTable) {
            if (teacherScheduleRecord.TeacherId == teacherId && 
                teacherScheduleRecord.Date == date && 
                teacherScheduleRecord.TimeSlot == timeSlot &&
                teacherScheduleRecord.IsWorked){
                return true;
            }
        }
        return false;
    }
    public List<TeacherScheduleRecord> GetTeacherDaySchedule(DateOnly date, int teacherId){
        List<TeacherScheduleRecord> teacherDaySchedule = new List<TeacherScheduleRecord>();
        foreach(var record in ScheduleTable){
            if(record.Date == date && record.TeacherId == teacherId && record.IsWorked){
                teacherDaySchedule.Add(record);
            }
        }
        return teacherDaySchedule;
    }
    public void AddNewOne(DateOnly date, TimeSlot timeSlot, int teacherId){
        TeacherScheduleRecord newTeacherScheduleRecord =  new TeacherScheduleRecord(date, timeSlot, teacherId, true);
        ScheduleTable.Add(newTeacherScheduleRecord);
        SaveScheduleTable();
    }
    public void MarkIsNotWorked(TeacherScheduleRecord teacherScheduleRecord){
        teacherScheduleRecord.IsWorked = false;
        SaveScheduleTable();
    }
}