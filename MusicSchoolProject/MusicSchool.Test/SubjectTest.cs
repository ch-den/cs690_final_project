namespace MusicSchool.Test;
using MusicSchool;
public class SubjectTest{
    [Fact]
    public void SubjectConstructorTest(){
        Subject subject = new Subject(1,"Subject #1");
        Assert.NotNull(subject);
        Assert.Equal(1,subject.Id);
        Assert.Equal("Subject #1",subject.Name);
    }
}