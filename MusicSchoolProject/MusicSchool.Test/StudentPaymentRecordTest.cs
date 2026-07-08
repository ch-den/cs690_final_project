namespace MusicSchool.Test;
using MusicSchool;
public class StudentPaymentRecordTest{
    [Fact]
    public void StudentPaymentRecordConstructorTest(){
        StudentPaymentRecord studentPaymentRecord = new StudentPaymentRecord(1,6,2026);
        Assert.NotNull(studentPaymentRecord);
        Assert.Equal(1,studentPaymentRecord.StudentId);
        Assert.Equal(6,studentPaymentRecord.Month);
        Assert.Equal(2026,studentPaymentRecord.Year);
    }
}