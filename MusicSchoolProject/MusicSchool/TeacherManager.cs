using System.Text.Json;
namespace MusicSchool;
public class TeacherManager{
    public List<Teacher> Teachers { get;} = new List<Teacher>();
    private string _teacherFileName = "Teachers.txt";
    public TeacherManager(){
        }
    public void LoadTeachers(){
        if (!File.Exists(_teacherFileName)) return;
        string jsonString = File.ReadAllText(_teacherFileName);
        if (!string.IsNullOrWhiteSpace(jsonString)){
            List<Teacher> loadedTeachers = JsonSerializer.Deserialize<List<Teacher>>(jsonString);
            if (loadedTeachers != null){
                Teachers.Clear();
                Teachers.AddRange(loadedTeachers);
            }
        }
    }
    public void SaveTeachers(){
        var options = new JsonSerializerOptions {WriteIndented = true};
        string jsonString = JsonSerializer.Serialize(Teachers, options);
        File.WriteAllText(_teacherFileName, jsonString);
    }   
    public Teacher? GetTeacherById(int id){
    foreach (var teacher in Teachers){
        if (teacher.Id == id) return teacher;
    }
    return null;
} 
}