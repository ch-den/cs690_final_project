using System.Text.Json;
namespace MusicSchool;
public class SubjectManager{
    public List<Subject> Subjects { get;} = new List<Subject>();
    private string _subjectFileName = "Subjects.txt";
    public SubjectManager(){
        }
    public void LoadSubjects(){
        if (!File.Exists(_subjectFileName)) return;
        string jsonString = File.ReadAllText(_subjectFileName);
        if (!string.IsNullOrWhiteSpace(jsonString)){
            List<Subject> loadedSubjects = JsonSerializer.Deserialize<List<Subject>>(jsonString);
            if (loadedSubjects != null){
                Subjects.Clear();
                Subjects.AddRange(loadedSubjects);
            }
        }
    }
    public void SaveSubjects(){
        var options = new JsonSerializerOptions {WriteIndented = true};
        string jsonString = JsonSerializer.Serialize(Subjects, options);
        File.WriteAllText(_subjectFileName, jsonString);
}    public List<Subject> GetAllSubjects(){
        return Subjects.ToList(); 
    }
    public Subject? GetSubjectById(int id){
    foreach (var subject in Subjects){
        if (subject.Id == id) return subject;
    }
    return null;
    }
}