namespace MusicSchool;
public class StudentPaymentRecord{
    public int StudentId { get; init; }
    public int Year{ get;init; }
    public int Month{ get;init; }
    public bool IsPaid{ get;init; }
    public StudentPaymentRecord(int studentId, int year, int month, bool isPaid){
        StudentId = studentId;
        Year = year;
        Month = month;
        IsPaid = isPaid;
    }
}