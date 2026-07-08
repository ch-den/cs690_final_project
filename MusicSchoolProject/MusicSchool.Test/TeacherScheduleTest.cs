namespace MusicSchool.Test;
using MusicSchool;
using System.Text.Json;
public class TeacherScheduleTest{
    [Fact]
    public void TeacherScheduleConstructorTest(){
        TeacherSchedule teacherSchedule = new TeacherSchedule();
        Assert.NotNull(teacherSchedule);
    }
    [Fact]
    public void TeacherScheduleLoadScheduleTableTest(){
        string _scheduleTableFileName = "TeacherSchedule.txt";
        
        try {
            DateOnly date = new DateOnly(2026, 6, 30);
            List<TeacherScheduleRecord> ScheduleTable = new List<TeacherScheduleRecord>();
            TeacherScheduleRecord teacherScheduleRecord1 = new TeacherScheduleRecord(date, TimeSlot.slot08, 1, true);
            TeacherScheduleRecord teacherScheduleRecord2 = new TeacherScheduleRecord(date, TimeSlot.slot09, 1, false);
            ScheduleTable.Add(teacherScheduleRecord1);
            ScheduleTable.Add(teacherScheduleRecord2);
            
            var options = new JsonSerializerOptions {WriteIndented = true};
            string jsonString = JsonSerializer.Serialize(ScheduleTable, options);
            File.WriteAllText(_scheduleTableFileName, jsonString);
            TeacherSchedule teacherSchedule = new TeacherSchedule();
            teacherSchedule.LoadScheduleTable();
            Assert.Equal(teacherScheduleRecord1.Date, teacherSchedule.ScheduleTable[0].Date);
            Assert.Equal(teacherScheduleRecord1.TimeSlot, teacherSchedule.ScheduleTable[0].TimeSlot);
            Assert.Equal(teacherScheduleRecord1.TeacherId, teacherSchedule.ScheduleTable[0].TeacherId);
            Assert.Equal(teacherScheduleRecord1.IsWorked, teacherSchedule.ScheduleTable[0].IsWorked);
            Assert.Equal(teacherScheduleRecord2.Date, teacherSchedule.ScheduleTable[1].Date);
            Assert.Equal(teacherScheduleRecord2.TimeSlot, teacherSchedule.ScheduleTable[1].TimeSlot);
            Assert.Equal(teacherScheduleRecord2.TeacherId, teacherSchedule.ScheduleTable[1].TeacherId);
            Assert.Equal(teacherScheduleRecord2.IsWorked, teacherSchedule.ScheduleTable[1].IsWorked);
        }
        finally {
            if (File.Exists(_scheduleTableFileName)) {
                File.Delete(_scheduleTableFileName);
            }
        }
    }
    [Fact]
    public void TeacherScheduleSaveScheduleTableTest(){
        string _scheduleTableFileName = "TeacherSchedule.txt";
        try{
            DateOnly date = new DateOnly(2026, 6, 30);
            TeacherScheduleRecord teacherScheduleRecord1 = new TeacherScheduleRecord(date, TimeSlot.slot08, 1, true);
            TeacherScheduleRecord teacherScheduleRecord2 = new TeacherScheduleRecord(date, TimeSlot.slot09, 1, false);
            TeacherSchedule teacherSchedule = new TeacherSchedule();
            teacherSchedule.ScheduleTable.Add(teacherScheduleRecord1);
            teacherSchedule.ScheduleTable.Add(teacherScheduleRecord2);
            teacherSchedule.SaveScheduleTable();
            if (!File.Exists(_scheduleTableFileName)) return;
            string jsonString = File.ReadAllText(_scheduleTableFileName);
            List<TeacherScheduleRecord>? loadedScheduleTable = JsonSerializer.Deserialize<List<TeacherScheduleRecord>>(jsonString);
            Assert.NotNull(loadedScheduleTable);
            Assert.Equal(teacherScheduleRecord1.Date, loadedScheduleTable[0].Date);
            Assert.Equal(teacherScheduleRecord1.TimeSlot, loadedScheduleTable[0].TimeSlot);
            Assert.Equal(teacherScheduleRecord1.TeacherId, loadedScheduleTable[0].TeacherId);
            Assert.Equal(teacherScheduleRecord1.IsWorked, loadedScheduleTable[0].IsWorked);
            Assert.Equal(teacherScheduleRecord2.Date, loadedScheduleTable[1].Date);
            Assert.Equal(teacherScheduleRecord2.TimeSlot, loadedScheduleTable[1].TimeSlot);
            Assert.Equal(teacherScheduleRecord2.TeacherId, loadedScheduleTable[1].TeacherId);
            Assert.Equal(teacherScheduleRecord2.IsWorked, loadedScheduleTable[1].IsWorked);
        
        }
        finally {
            if (File.Exists(_scheduleTableFileName)) {
                File.Delete(_scheduleTableFileName);
            }
        }
    }
    [Fact]
    public void TeacherScheduleGetAvailableTeacherIdsTest(){
        DateOnly date = new DateOnly(2026, 6, 30);
        TeacherScheduleRecord teacherScheduleRecord1 = new TeacherScheduleRecord(date, TimeSlot.slot08, 1, true);
        TeacherScheduleRecord teacherScheduleRecord2 = new TeacherScheduleRecord(date, TimeSlot.slot09, 2, false);
        TeacherSchedule teacherSchedule = new TeacherSchedule();
        teacherSchedule.ScheduleTable.Add(teacherScheduleRecord1);
        teacherSchedule.ScheduleTable.Add(teacherScheduleRecord2);
        List<int> availableTeacherIds = teacherSchedule.GetAvailableTeacherIds(date,TimeSlot.slot08);
        Assert.Equal(1,availableTeacherIds[0]);
    }
    [Fact]
    public void TeacherScheduleIsWorkTimeAlreadyRegisteredTest(){
        DateOnly date = new DateOnly(2026, 6, 30);
        TeacherScheduleRecord teacherScheduleRecord1 = new TeacherScheduleRecord(date, TimeSlot.slot08, 1, true);
        TeacherScheduleRecord teacherScheduleRecord2 = new TeacherScheduleRecord(date, TimeSlot.slot09, 2, false);
        TeacherSchedule teacherSchedule = new TeacherSchedule();
        teacherSchedule.ScheduleTable.Add(teacherScheduleRecord1);
        teacherSchedule.ScheduleTable.Add(teacherScheduleRecord2);
        bool isWorkTimeAlreadyRegistered1 = teacherSchedule.IsWorkTimeAlreadyRegistered(1,date,TimeSlot.slot08);
        bool isWorkTimeAlreadyRegistered2 = teacherSchedule.IsWorkTimeAlreadyRegistered(2,date,TimeSlot.slot08);
        Assert.True(isWorkTimeAlreadyRegistered1);
        Assert.False(isWorkTimeAlreadyRegistered2);
    }
    [Fact]
    public void TeacherScheduleGetTeacherDayScheduleTest(){
        DateOnly date = new DateOnly(2026, 6, 30);
        TeacherScheduleRecord teacherScheduleRecord1 = new TeacherScheduleRecord(date, TimeSlot.slot08, 1, true);
        TeacherScheduleRecord teacherScheduleRecord2 = new TeacherScheduleRecord(date, TimeSlot.slot09, 2, false);
        TeacherSchedule teacherSchedule = new TeacherSchedule();
        teacherSchedule.ScheduleTable.Add(teacherScheduleRecord1);
        teacherSchedule.ScheduleTable.Add(teacherScheduleRecord2);
        List<TeacherScheduleRecord>  teacherDaySchedule1 = teacherSchedule.GetTeacherDaySchedule(date,1);
        List<TeacherScheduleRecord>  teacherDaySchedule2 = teacherSchedule.GetTeacherDaySchedule(date,2);
        Assert.Equal(teacherScheduleRecord1,teacherDaySchedule1[0]);
        Assert.Empty(teacherDaySchedule2);
    }
    [Fact]
    public void TeacherScheduleAddNewOneTest(){
        DateOnly date = new DateOnly(2026, 6, 30);
        TeacherSchedule scheduleTable = new TeacherSchedule(); 
        string _scheduleTableFileName = "TeacherSchedule.txt";
        try{
            scheduleTable.AddNewOne(date,TimeSlot.slot08, 1);
            if (!File.Exists(_scheduleTableFileName)) return;
            string jsonString = File.ReadAllText(_scheduleTableFileName);
            List<TeacherScheduleRecord>? loadedScheduleTable = JsonSerializer.Deserialize<List<TeacherScheduleRecord>>(jsonString);
            Assert.NotNull(loadedScheduleTable);
            Assert.Equal(date,loadedScheduleTable[0].Date);
            Assert.Equal(TimeSlot.slot08,loadedScheduleTable[0].TimeSlot);
            Assert.Equal(1,loadedScheduleTable[0].TeacherId);
            Assert.True(loadedScheduleTable[0].IsWorked);
        }finally {
            if (File.Exists(_scheduleTableFileName)) {
                File.Delete(_scheduleTableFileName);
            }
        }

    }
    [Fact]
    public void  TeacherScheduleMarkIsNotWorkedTest(){
        DateOnly date = new DateOnly(2026, 6, 30);
        TeacherScheduleRecord teacherScheduleRecord = new TeacherScheduleRecord(date, TimeSlot.slot08, 1, true);
        TeacherSchedule scheduleTable = new TeacherSchedule();
        scheduleTable.ScheduleTable.Add(teacherScheduleRecord);
        string _scheduleTableFileName = "TeacherSchedule.txt";
        try{
            scheduleTable.MarkIsNotWorked(teacherScheduleRecord);
            if (!File.Exists(_scheduleTableFileName)) return;
            string jsonString = File.ReadAllText(_scheduleTableFileName);
            List<TeacherScheduleRecord>? loadedScheduleTable = JsonSerializer.Deserialize<List<TeacherScheduleRecord>>(jsonString);
            Assert.NotNull(loadedScheduleTable);
            Assert.False(loadedScheduleTable[0].IsWorked);
        }finally {
            if (File.Exists(_scheduleTableFileName)) {
                File.Delete(_scheduleTableFileName);
            }
        }
    }
}