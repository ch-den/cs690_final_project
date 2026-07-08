namespace MusicSchool.Test;
using MusicSchool;
using System.Text.Json;
public class TeacherQualificationsTest{
    [Fact]
    public void TeacherQualificationsConstuctorTest(){
        TeacherQualifications teacherQualifications = new TeacherQualifications();
        Assert.NotNull(teacherQualifications);
    }
    [Fact]
    public void TeacherQualificationsLoadTeacherQualificationRecordsTest(){
        string _teacherQualificationsFileName = "TeacherQualifications.txt";
        List<TeacherQualificationRecord> teacherQualificationsList = new List<TeacherQualificationRecord>();
        TeacherQualificationRecord teacherQualificationRecord = new TeacherQualificationRecord(1,2);
        teacherQualificationsList.Add(teacherQualificationRecord);
        try{
            var options = new JsonSerializerOptions {WriteIndented = true};
            string jsonString = JsonSerializer.Serialize(teacherQualificationsList, options);
            File.WriteAllText(_teacherQualificationsFileName, jsonString);
            TeacherQualifications teacherQualifications = new TeacherQualifications();
            teacherQualifications.LoadTeacherQualificationRecords();
            Assert.Equal(teacherQualificationRecord.TeacherId,teacherQualifications.teacherQualificationRecords[0].TeacherId);
            Assert.Equal(teacherQualificationRecord.SubjectId,teacherQualifications.teacherQualificationRecords[0].SubjectId);
        }
        finally {
            if (File.Exists(_teacherQualificationsFileName)) {
                File.Delete(_teacherQualificationsFileName);
            }
        }
    }
    [Fact]
    public void TeacherQualificationsSaveTeacherQualificationRecordsTest(){
        TeacherQualificationRecord teacherQualificationRecord = new TeacherQualificationRecord(1,2);
        TeacherQualifications teacherQualifications = new TeacherQualifications();
        teacherQualifications.teacherQualificationRecords.Add(teacherQualificationRecord);
        string _teacherQualificationsFileName = "TeacherQualifications.txt";
        try{
            teacherQualifications.SaveTeacherQualificationRecords();
            if (!File.Exists(_teacherQualificationsFileName)) return;
            string jsonString = File.ReadAllText(_teacherQualificationsFileName);
            List<TeacherQualificationRecord>? loadedTeacherQualificationRecord = JsonSerializer.Deserialize<List<TeacherQualificationRecord>>(jsonString);  
            Assert.NotNull(loadedTeacherQualificationRecord);
            Assert.Equal(teacherQualificationRecord.TeacherId,loadedTeacherQualificationRecord[0].TeacherId);
            Assert.Equal(teacherQualificationRecord.SubjectId,loadedTeacherQualificationRecord[0].SubjectId);
        }
        finally {
            if (File.Exists(_teacherQualificationsFileName)) {
                File.Delete(_teacherQualificationsFileName);
            }
        }
    }
    [Fact]
    public void TeacherQualificationsGetTeacherIdsBySubjectTest(){
        TeacherQualificationRecord teacherQualificationRecord = new TeacherQualificationRecord(1,2);
        TeacherQualifications teacherQualifications = new TeacherQualifications();
        teacherQualifications.teacherQualificationRecords.Add(teacherQualificationRecord);
        List<int> teacherIdsBySubject = teacherQualifications.GetTeacherIdsBySubject(2);
        Assert.NotNull(teacherIdsBySubject);
        Assert.Equal(teacherQualificationRecord.TeacherId, teacherIdsBySubject[0]);

    }
}