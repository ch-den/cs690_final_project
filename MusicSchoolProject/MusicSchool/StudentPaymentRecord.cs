namespace MusicSchool;
public class StudentPaymentRecord{
    public int StudentId { get; init; }
    public int Month{ get;init; }
    public int Year{ get;init; }
    
    public StudentPaymentRecord(int studentId, int month, int year){
        StudentId = studentId;
        Year = year;
        Month = month;
    }
}