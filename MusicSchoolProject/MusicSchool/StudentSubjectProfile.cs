namespace MusicSchool;
public class StudentSubjectProfile{
    public int StudentId { get;init; }
    public int SubjectId { get;init; }
    public AcademicLevel CurrentLevel { get;set; }
    public int Progress { get;set; }
    public StudentSubjectProfile(int studentId, int subjectId, AcademicLevel currentLevel, int progress){
        StudentId = studentId;
        SubjectId = subjectId;
        CurrentLevel = currentLevel;
        Progress  = progress;
    }
}