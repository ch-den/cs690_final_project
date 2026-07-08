namespace MusicSchool.Test;
using MusicSchool;

public class LessonStatuslTests{
    [Fact]
    public void LessonStatusMailTest(){
        Assert.Equal(0, (int)LessonStatus.schedulled);
        Assert.Equal(1, (int)LessonStatus.cancelledNoPaymentDue);
        Assert.Equal(2, (int)LessonStatus.cancelledTeacherAbsent);
    }
}