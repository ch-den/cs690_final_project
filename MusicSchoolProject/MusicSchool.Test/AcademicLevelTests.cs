namespace MusicSchool.Test;
using MusicSchool;

public class AcademicLevelTests{
    [Fact]
    public void AcademicLevelTest(){
        Assert.Equal(0, (int)AcademicLevel.beginner);
        Assert.Equal(1, (int)AcademicLevel.elementary);
        Assert.Equal(2, (int)AcademicLevel.intermediate);
        Assert.Equal(3, (int)AcademicLevel.lateintermediate);
        Assert.Equal(4, (int)AcademicLevel.advanced);
        Assert.Equal(5, (int)AcademicLevel.diploma);
    }
}
