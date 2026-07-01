namespace MusicSchool;
public class StudentSubjectProfile{
    public int StudentId { get;init; }
    public int SubjectId { get;init; }
    public AcademicLevel CurrentLevel { get;init; }
    public int Progress { get;init; }
    public StudentSubjectProfile(int studentId, int subjectId, AcademicLevel currentLevel, int progress){
        StudentId = studentId;
        SubjectId = subjectId;
        CurrentLevel = currentLevel;
        Progress  = progress;
    }
}