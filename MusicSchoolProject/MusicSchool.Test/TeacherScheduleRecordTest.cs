namespace MusicSchool.Test;
using MusicSchool;
public class TeacherScheduleRecordTest{
    [Fact]
    public void TeacherScheduleRecordTestMain(){
        DateOnly date = new DateOnly(2026, 6, 30);
        TeacherScheduleRecord teacherScheduleRecord = 
            new TeacherScheduleRecord(date, TimeSlot.slot08, 1, true);
        Assert.Equal(date, teacherScheduleRecord.Date );
        Assert.Equal(TimeSlot.slot08, teacherScheduleRecord.TimeSlot );
        Assert.Equal(1, teacherScheduleRecord.TeacherId);
        Assert.True(teacherScheduleRecord.IsWorked);
        }
}