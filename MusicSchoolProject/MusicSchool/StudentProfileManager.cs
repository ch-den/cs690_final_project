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
    public void UpdateProgress(int studentId, int subjectId, int newProgress){
        foreach(var studentSubjectProfile in StudentProfiles){
            if(studentSubjectProfile.StudentId == studentId &&
            studentSubjectProfile.SubjectId == subjectId){
                studentSubjectProfile.Progress = newProgress;
                SaveStudentProfiles();
            }
        }
    }
    public bool IsInitialLevelSet(int studentId, int subjectId){
        bool isInitialLevelSet = false;
        foreach(var studentSubjectProfile in StudentProfiles){
            if(studentSubjectProfile.StudentId == studentId &&
            studentSubjectProfile.SubjectId == subjectId){
                isInitialLevelSet = true;
            }
        }
        return isInitialLevelSet;
    }
    public void SetInitialAcademicLevel(int studentId, int subjectId, AcademicLevel academicLevel){
        StudentSubjectProfile newStudentSubjectProfile = new StudentSubjectProfile(studentId, subjectId, academicLevel, 0);
        StudentProfiles.Add(newStudentSubjectProfile);
        SaveStudentProfiles();
    }
    public bool HasMaximumAcademicLevel(int studentId,int subjectId){
        bool hasStudentMaximumAcademicLevel = false;
        foreach(var studentSubjectProfile in StudentProfiles){
            if (studentSubjectProfile.StudentId == studentId &&
            studentSubjectProfile.SubjectId == subjectId &&
            studentSubjectProfile.CurrentLevel == AcademicLevel.diploma){
                hasStudentMaximumAcademicLevel = true;
            }
        }
        return hasStudentMaximumAcademicLevel;

    }
    public int GetCurrentLevelProgress(int studentId,int subjectId){
        int currectLevelProgress = 0;
        foreach(var studentSubjectProfile in StudentProfiles){
            if (studentSubjectProfile.StudentId == studentId &&
            studentSubjectProfile.SubjectId == subjectId){
               currectLevelProgress = studentSubjectProfile.Progress;
            }
        }
        return currectLevelProgress;

    }
    public void PromoteStudent(int studentId,int subjectId){
        foreach(var studentSubjectProfile in StudentProfiles){
            if (studentSubjectProfile.StudentId == studentId &&
            studentSubjectProfile.SubjectId == subjectId){
                studentSubjectProfile.CurrentLevel = studentSubjectProfile.CurrentLevel + 1;
                studentSubjectProfile.Progress = 0;
                SaveStudentProfiles();
            }
        }

    }
}
