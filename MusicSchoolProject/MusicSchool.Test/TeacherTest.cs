namespace MusicSchool.Test;
using MusicSchool;
public class TeacherTest{
    [Fact]
    public void TeacherConstructorTest(){
        Teacher teacher = new Teacher(1,"Teacher #1");
        Assert.NotNull(teacher);
        Assert.Equal(1,teacher.Id);
        Assert.Equal("Teacher #1",teacher.Name);
    }
}