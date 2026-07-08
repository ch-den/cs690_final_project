namespace MusicSchool.Test;
using MusicSchool;
public class TeacherQualificationRecordTest{
    [Fact]
    public void TeacherQualificationRecordConstructorTest(){
        TeacherQualificationRecord teacherQualificationRecord = new TeacherQualificationRecord(1,2);
        Assert.NotNull(teacherQualificationRecord);
        Assert.Equal(1,teacherQualificationRecord.TeacherId);
        Assert.Equal(2,teacherQualificationRecord.SubjectId);
    }
}
