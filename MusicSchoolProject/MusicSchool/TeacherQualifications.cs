using System.Text.Json;
namespace MusicSchool;
public class TeacherQualifications{
    public List<TeacherQualificationRecord> teacherQualificationRecords { get;} = new List<TeacherQualificationRecord>();
    private string _teacherQualificationsFileName = "TeacherQualifications.txt";
    public TeacherQualifications(){
        }
    public void LoadTeacherQualificationRecords(){
        if (!File.Exists(_teacherQualificationsFileName)) return;
        string jsonString = File.ReadAllText(_teacherQualificationsFileName);
        if (!string.IsNullOrWhiteSpace(jsonString)){
            List<TeacherQualificationRecord> loadedTeacherQualifications = JsonSerializer.Deserialize<List<TeacherQualificationRecord>>(jsonString);
            if (loadedTeacherQualifications != null){
                teacherQualificationRecords.Clear();
                teacherQualificationRecords.AddRange(loadedTeacherQualifications);
            }
        }
    }
    public void SaveTeacherQualificationRecords(){
        var options = new JsonSerializerOptions {WriteIndented = true};
        string jsonString = JsonSerializer.Serialize(teacherQualificationRecords , options);
        File.WriteAllText(_teacherQualificationsFileName, jsonString);
    }    
    public List<int> GetTeacherIdsBySubject(int subjectId){
    List<int> result = new List<int>();
    foreach (var record in teacherQualificationRecords){
        if (record.SubjectId == subjectId){
            result.Add(record.TeacherId);
        }
    }
    return result;
}
}