using System.Text.Json;
namespace MusicSchool;
public class StudentProfileManager{
    public List<StudentSubjectProfile> StudentProfiles { get;} = new List<StudentSubjectProfile>();
    private string _studentProfilesFileName = "StudentProfiles.txt";
    public StudentProfileManager(){
        }
    public void LoadStudentProfiles(){
        if (!File.Exists(_studentProfilesFileName)) return;
        string jsonString = File.ReadAllText(_studentProfilesFileName);
        if (!string.IsNullOrWhiteSpace(jsonString)){
            List<StudentSubjectProfile> loadedStudentProfiles = JsonSerializer.Deserialize<List<StudentSubjectProfile>>(jsonString);
            if (loadedStudentProfiles != null){
                StudentProfiles.Clear();
                StudentProfiles.AddRange(loadedStudentProfiles);
            }
        }
    }
    public void SaveStudentProfiles(){
        var options = new JsonSerializerOptions {WriteIndented = true};
        string jsonString = JsonSerializer.Serialize(StudentProfiles, options);
        File.WriteAllText(_studentProfilesFileName, jsonString);
    }
}
