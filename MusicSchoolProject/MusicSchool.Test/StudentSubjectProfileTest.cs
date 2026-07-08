namespace MusicSchool.Test;
using MusicSchool;
public class StudentSubjectProfileTest{
    [Fact]
    public void StudentSubjectProfileConstructorTest(){
        StudentSubjectProfile studentSubjectProfile = 
            new StudentSubjectProfile(1,2,AcademicLevel.beginner,50);
        Assert.NotNull(studentSubjectProfile);
        Assert.Equal(1,studentSubjectProfile.StudentId);
        Assert.Equal(2,studentSubjectProfile.SubjectId);
        Assert.Equal(AcademicLevel.beginner,studentSubjectProfile.CurrentLevel);
        Assert.Equal(50,studentSubjectProfile.Progress);
    }
}