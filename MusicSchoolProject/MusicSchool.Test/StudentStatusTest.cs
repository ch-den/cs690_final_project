namespace MusicSchool.Test;
using MusicSchool;

public class StudentStatusTests{
    [Fact]
    public void StudentStatusMainTest(){
        Assert.Equal(0, (int)StudentStatus.current);
        Assert.Equal(1, (int)StudentStatus.pendingPayment);
    }
}
