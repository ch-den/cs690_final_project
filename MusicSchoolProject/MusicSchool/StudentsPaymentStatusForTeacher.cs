namespace MusicSchool;
public class StudentsPaymentStatusForTeacher{
    public DateOnly LessonDate { get; init; }
    public TimeSlot LessonTimeSlot { get; init; }
    public string Student { get;init; }
    public StudentStatus PaymentStatus { get;init; }
    public StudentsPaymentStatusForTeacher(DateOnly lessonDate, TimeSlot lessonTimeSlot, string student, StudentStatus paymentStatus){
        LessonDate = lessonDate;
        LessonTimeSlot = lessonTimeSlot;
        Student = student;
        PaymentStatus = paymentStatus;
    }
}