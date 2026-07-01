using System.Text.Json;
namespace MusicSchool;
public class StudentManager{
    public List<Student> Students { get;} = new List<Student>();
    private string _studentFileName = "Students.txt";
    public StudentManager(){
        }
    public void LoadStudents(){
        if (!File.Exists(_studentFileName)) return;
        string jsonString = File.ReadAllText(_studentFileName);
        if (!string.IsNullOrWhiteSpace(jsonString)){
            List<Student> loadedStudents = JsonSerializer.Deserialize<List<Student>>(jsonString);
            if (loadedStudents != null){
                Students.Clear();
                Students.AddRange(loadedStudents);
            }
        }
    }
    public void SaveStudents(){
        var options = new JsonSerializerOptions {WriteIndented = true};
        string jsonString = JsonSerializer.Serialize(Students, options);
        File.WriteAllText(_studentFileName, jsonString);
    } 
    public Student CreateStudent(string name){
        int newId = GetNextId();
        var newStudent = new Student(newId, name);
        Students.Add(newStudent);
        SaveStudents();
        return newStudent;
    }  
    public int GetNextId(){
        if (Students.Count == 0){
            return 1;
        }
        int maxId = 0;
        foreach (var student in Students)
        {
            if (student.Id > maxId){
                maxId = student.Id;
            }
        }
        return maxId + 1;
    } 
    public Student GetStudentById(int id){
    foreach (var student in Students){
        if (student.Id == id) return student;
    }
    return null;
    }
}