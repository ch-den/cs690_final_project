namespace MusicSchool.Test;
using MusicSchool;
using System.Text.Json;
public class TeacherManagerTest{
    [Fact]
    public void TeacherManagerConstuctorTest(){
        TeacherManager teacherManager = new TeacherManager();
        Assert.NotNull(teacherManager);
    }
    [Fact]
    public void TeacherManagerLoadTeachersTest(){
        string _teacherFileName = "Teachers.txt";
        
        try {
            List<Teacher> teachers = new List<Teacher>();
            Teacher teacher1 = new Teacher(1, "Teacher #1");
            Teacher teacher2 = new Teacher(2, "Teacher #2");
            teachers.Add(teacher1);
            teachers.Add(teacher2);
            var options = new JsonSerializerOptions {WriteIndented = true};
            string jsonString = JsonSerializer.Serialize(teachers, options);
            File.WriteAllText(_teacherFileName, jsonString);
            TeacherManager teacherManager = new TeacherManager();
            teacherManager.LoadTeachers();
            Assert.Equal(teacher1.Id, teacherManager.Teachers[0].Id);
            Assert.Equal(teacher1.Name, teacherManager.Teachers[0].Name);
            Assert.Equal(teacher2.Id, teacherManager.Teachers[1].Id);
            Assert.Equal(teacher2.Name, teacherManager.Teachers[1].Name);
        }
        finally {
            if (File.Exists(_teacherFileName)) {
                File.Delete(_teacherFileName);
            }
        }
    }
    [Fact]
    public void TeacherManagerSaveTeachersTest(){
        string _teacherFileName = "Teachers.txt";   
        try{
            TeacherManager teacherManager = new TeacherManager();
            Teacher teacher1 = new Teacher(1, "Teacher #1");
            Teacher teacher2 = new Teacher(2, "Teacher #2");
            teacherManager.Teachers.Add(teacher1);
            teacherManager.Teachers.Add(teacher2);
            teacherManager.SaveTeachers();
            if (!File.Exists(_teacherFileName)) return;
            string jsonString = File.ReadAllText(_teacherFileName);
            List<Teacher>? loadedTeachers = JsonSerializer.Deserialize<List<Teacher>>(jsonString);
            Assert.NotNull(loadedTeachers);
            Assert.Equal(teacher1.Id, loadedTeachers[0].Id);
            Assert.Equal(teacher1.Name, loadedTeachers[0].Name);
            Assert.Equal(teacher2.Id, loadedTeachers[1].Id);
            Assert.Equal(teacher2.Name, loadedTeachers[1].Name);

        }
        finally {
            if (File.Exists(_teacherFileName)) {
                File.Delete(_teacherFileName);
            }
        }
    }
    [Fact]
    public void TeacherManagerGetTeacherByIdTest(){
        TeacherManager teacherManager = new TeacherManager();
        Teacher teacher1 = new Teacher(1, "Teacher #1");
        Teacher teacher2 = new Teacher(2, "Teacher #2");
        teacherManager.Teachers.Add(teacher1);
        teacherManager.Teachers.Add(teacher2);
        Teacher? teacherById1 = teacherManager.GetTeacherById(1);
        Teacher? teacherById2 = teacherManager.GetTeacherById(2);
        Assert.NotNull(teacherById1);
        Assert.NotNull(teacherById2);
        Assert.Equal(teacher1,teacherById1);
        Assert.Equal(teacher2,teacherById2);
    }
}