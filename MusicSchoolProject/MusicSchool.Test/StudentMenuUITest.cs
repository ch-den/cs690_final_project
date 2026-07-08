namespace MusicSchool.Test;
using MusicSchool;
public class StudentMenuUITest{
    [Fact]
    public void StudentMenuUIConstructorStudentTest(){
        Student student = new Student(1,"Student #1");
        StudentMenuUI studentMenuUIStudent = new StudentMenuUI(student);
        Assert.NotNull(studentMenuUIStudent);
        Assert.Equal(student,studentMenuUIStudent.Student);
        Assert.False(studentMenuUIStudent.IsCreationTrigger);
        Assert.Equal(student.Name,studentMenuUIStudent.DisplayText);
    }
    [Fact]
    public void StudentMenuUIConstructorStringTest(){
        StudentMenuUI studentMenuUIString = new StudentMenuUI("Add new one");
        Assert.NotNull(studentMenuUIString);
        Assert.Null(studentMenuUIString.Student);
        Assert.True(studentMenuUIString.IsCreationTrigger);
        Assert.Equal("Add new one",studentMenuUIString.DisplayText);
    }
}