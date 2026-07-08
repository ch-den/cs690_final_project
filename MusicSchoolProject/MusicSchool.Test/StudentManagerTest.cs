namespace MusicSchool.Test;
using MusicSchool;
using System.Text.Json;
public class StudentManagerTest{
    [Fact]
    public void StudentManagerConstuctorTest(){
        StudentManager studentManager = new StudentManager();
        Assert.NotNull(studentManager);
    }
    [Fact]
    public void StudentManagerLoadStudentsTest(){
        string _studentFileName = "Students.txt";
        try{
            List<Student> studentList = new List<Student>();
            Student student1 = new Student(1, "Student #1");
            Student student2 = new Student(2, "Student #2");
            studentList.Add(student1);
            studentList.Add(student2);
            var options = new JsonSerializerOptions {WriteIndented = true};
            string jsonString = JsonSerializer.Serialize(studentList, options);
            File.WriteAllText(_studentFileName, jsonString);
            StudentManager studentManager = new StudentManager();
            studentManager.LoadStudents();
            Assert.Equal(student1.Id, studentManager.Students[0].Id);
            Assert.Equal(student1.Name, studentManager.Students[0].Name);
            Assert.Equal(student2.Id, studentManager.Students[1].Id);
            Assert.Equal(student2.Name, studentManager.Students[1].Name);

        }
        finally {
            if (File.Exists(_studentFileName)) {
                File.Delete(_studentFileName);
            }
        }
    }
    [Fact]
    public void StudentManagerSaveStudentsTest(){
        string _studentFileName = "Students.txt";
        try{
            StudentManager studentManager = new StudentManager();
            Student student1 = new Student(1, "Student #1");
            Student student2 = new Student(2, "Student #2");
            studentManager.Students.Add(student1);
            studentManager.Students.Add(student2);
            studentManager.SaveStudents();
            if (!File.Exists(_studentFileName)) return;
            string jsonString = File.ReadAllText(_studentFileName);
            List<Student>? loadedStudents = JsonSerializer.Deserialize<List<Student>>(jsonString);
            Assert.NotNull(loadedStudents);
            Assert.Equal(student1.Id, loadedStudents[0].Id);
            Assert.Equal(student1.Name, loadedStudents[0].Name);
            Assert.Equal(student2.Id, loadedStudents[1].Id);
            Assert.Equal(student2.Name, loadedStudents[1].Name);
        }   
        finally {
            if (File.Exists(_studentFileName)) {
                File.Delete(_studentFileName);
            }
        }
    }
    [Fact]
    public void StudentManagerCreateStudentTest(){
        string _studentFileName = "Students.txt";
        try{
            StudentManager studentManager = new StudentManager();
            studentManager.CreateStudent("Student #1");
            if (!File.Exists(_studentFileName)) return;
            string jsonString = File.ReadAllText(_studentFileName);
            List<Student>? loadedStudents = JsonSerializer.Deserialize<List<Student>>(jsonString);
            Assert.NotNull(loadedStudents);
            Assert.Equal("Student #1", loadedStudents[0].Name);
        }
        finally {
            if (File.Exists(_studentFileName)) {
                File.Delete(_studentFileName);
            }
        }
    }
    [Fact]
    public void StudentManagerGetNextIdTest(){
        StudentManager studentManager = new StudentManager();
        Student student = new Student(1, "Student #1");
        studentManager.Students.Add(student);
        int nextId = studentManager.GetNextId();
        Assert.Equal(student.Id+1, nextId);
    }
    [Fact]
    public void StudentManagerGetStudentByIdTest(){
        StudentManager studentManager = new StudentManager();
        Student student = new Student(1, "Student #1");
        studentManager.Students.Add(student);
        Student studentById = studentManager.GetStudentById(1);
        Assert.Equal(student, studentById);
    }
}
