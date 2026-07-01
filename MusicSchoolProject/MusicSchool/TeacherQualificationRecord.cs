namespace MusicSchool;
public class TeacherQualificationRecord{
    public int TeacherId { get; init; }
    public int SubjectId{ get;init; }
    public TeacherQualificationRecord(int teacherId, int subjectId){
        TeacherId = teacherId;
        SubjectId = subjectId;
    }
}