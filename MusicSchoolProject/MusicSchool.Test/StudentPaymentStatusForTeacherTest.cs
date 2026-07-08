namespace MusicSchool.Test;
using MusicSchool;
public class StudentsPaymentStatusForTeacherTest{
    [Fact]
    public void StudentsPaymentStatusForTeacherConstructorTest(){
        DateOnly date = new DateOnly(2026, 6, 30);
        StudentsPaymentStatusForTeacher studentsPaymentStatusForTeacher = 
            new StudentsPaymentStatusForTeacher(date,TimeSlot.slot09, "Student #1",StudentStatus.current);
        Assert.NotNull(studentsPaymentStatusForTeacher);
        Assert.Equal(date,studentsPaymentStatusForTeacher.LessonDate);
        Assert.Equal(TimeSlot.slot09,studentsPaymentStatusForTeacher.LessonTimeSlot);
        Assert.Equal("Student #1",studentsPaymentStatusForTeacher.Student);
        Assert.Equal(StudentStatus.current,studentsPaymentStatusForTeacher.PaymentStatus);
    }
}