namespace MusicSchool.Test;
using MusicSchool;
using System.Text.Json;
public class StudentProfileManagerTest{
    [Fact]
    public void StudentProfileManagerConstructorTest(){
        StudentProfileManager studentProfileManager = new StudentProfileManager();
        Assert.NotNull(studentProfileManager);
    }
    [Fact]
    public void StudentProfileManagerLoadStudentProfilesTest(){
        string _studentProfilesFileName = "StudentProfiles.txt";
        try{
            List<StudentSubjectProfile> studentSubjectProfileList = new List<StudentSubjectProfile>();
            StudentSubjectProfile studentSubjectProfile1 = 
            new StudentSubjectProfile(1,2,AcademicLevel.beginner,50);
            StudentSubjectProfile studentSubjectProfile2 = 
            new StudentSubjectProfile(2,1,AcademicLevel.diploma,99);
            studentSubjectProfileList.Add(studentSubjectProfile1);
            studentSubjectProfileList.Add(studentSubjectProfile2);
            var options = new JsonSerializerOptions {WriteIndented = true};
            string jsonString = JsonSerializer.Serialize(studentSubjectProfileList, options);
            File.WriteAllText(_studentProfilesFileName, jsonString);
            StudentProfileManager studentProfileManager = new StudentProfileManager();
            studentProfileManager.LoadStudentProfiles();
            Assert.Equal(studentSubjectProfile1.StudentId,studentProfileManager.StudentProfiles[0].StudentId);
            Assert.Equal(studentSubjectProfile1.SubjectId,studentProfileManager.StudentProfiles[0].SubjectId);
            Assert.Equal(studentSubjectProfile1.CurrentLevel,studentProfileManager.StudentProfiles[0].CurrentLevel);
            Assert.Equal(studentSubjectProfile1.Progress,studentProfileManager.StudentProfiles[0].Progress);
            Assert.Equal(studentSubjectProfile2.StudentId,studentProfileManager.StudentProfiles[1].StudentId);
            Assert.Equal(studentSubjectProfile2.StudentId,studentProfileManager.StudentProfiles[1].StudentId);
            Assert.Equal(studentSubjectProfile2.StudentId,studentProfileManager.StudentProfiles[1].StudentId);
            Assert.Equal(studentSubjectProfile2.StudentId,studentProfileManager.StudentProfiles[1].StudentId);
        }
        finally {
            if (File.Exists(_studentProfilesFileName)) {
                File.Delete(_studentProfilesFileName);
            }
        }
    }
    [Fact]
    public void StudentProfileManagerSaveStudentProfilesTest(){
        string _studentProfilesFileName = "StudentProfiles.txt";
        try{
            StudentProfileManager studentProfileManager = new StudentProfileManager();
            StudentSubjectProfile studentSubjectProfile1 = 
            new StudentSubjectProfile(1,2,AcademicLevel.beginner,50);
            StudentSubjectProfile studentSubjectProfile2 = 
            new StudentSubjectProfile(2,1,AcademicLevel.diploma,99);
            studentProfileManager.StudentProfiles.Add(studentSubjectProfile1);
            studentProfileManager.StudentProfiles.Add(studentSubjectProfile2);
            studentProfileManager.SaveStudentProfiles();
            if (!File.Exists(_studentProfilesFileName)) return;
            string jsonString = File.ReadAllText(_studentProfilesFileName);
            List<StudentSubjectProfile>? loadedStudentProfiles = JsonSerializer.Deserialize<List<StudentSubjectProfile>>(jsonString);
            Assert.NotNull(loadedStudentProfiles);
            Assert.Equal(studentSubjectProfile1.StudentId,loadedStudentProfiles[0].StudentId);
            Assert.Equal(studentSubjectProfile1.SubjectId,loadedStudentProfiles[0].SubjectId);
            Assert.Equal(studentSubjectProfile1.CurrentLevel,loadedStudentProfiles[0].CurrentLevel);
            Assert.Equal(studentSubjectProfile1.Progress,loadedStudentProfiles[0].Progress);
            Assert.Equal(studentSubjectProfile2.StudentId,loadedStudentProfiles[1].StudentId);
            Assert.Equal(studentSubjectProfile2.StudentId,loadedStudentProfiles[1].StudentId);
            Assert.Equal(studentSubjectProfile2.StudentId,loadedStudentProfiles[1].StudentId);
            Assert.Equal(studentSubjectProfile2.StudentId,loadedStudentProfiles[1].StudentId);
        }
        finally {
            if (File.Exists(_studentProfilesFileName)) {
                File.Delete(_studentProfilesFileName);
            }
        }
    }
    [Fact]
    public void StudentProfileManagerUpdateProgresslTest(){
        string _studentProfilesFileName = "StudentProfiles.txt";
        try{
            StudentProfileManager studentProfileManager = new StudentProfileManager();
            StudentSubjectProfile studentSubjectProfile = 
            new StudentSubjectProfile(1,2,AcademicLevel.beginner,50);
            studentProfileManager.StudentProfiles.Add(studentSubjectProfile);
            studentProfileManager.UpdateProgress(1,2,55);
            if (!File.Exists(_studentProfilesFileName)) return;
            string jsonString = File.ReadAllText(_studentProfilesFileName);
            List<StudentSubjectProfile>? loadedStudentProfiles = JsonSerializer.Deserialize<List<StudentSubjectProfile>>(jsonString);
            Assert.NotNull(loadedStudentProfiles);
            Assert.Equal(studentSubjectProfile.StudentId,loadedStudentProfiles[0].StudentId);
            Assert.Equal(studentSubjectProfile.SubjectId,loadedStudentProfiles[0].SubjectId);
            Assert.Equal(studentSubjectProfile.CurrentLevel,loadedStudentProfiles[0].CurrentLevel);
            Assert.Equal(55,loadedStudentProfiles[0].Progress);
        }
        finally {
            if (File.Exists(_studentProfilesFileName)) {
                File.Delete(_studentProfilesFileName);
            }
        }
    }
    [Fact]
    public void StudentProfileManagerIsInitialLevelSetTest(){   
        StudentProfileManager studentProfileManager = new StudentProfileManager();
        StudentSubjectProfile studentSubjectProfile1 = 
        new StudentSubjectProfile(1,2,AcademicLevel.beginner,50);
        StudentSubjectProfile studentSubjectProfile2 = 
        new StudentSubjectProfile(2,1,AcademicLevel.diploma,99);
        studentProfileManager.StudentProfiles.Add(studentSubjectProfile1);
        studentProfileManager.StudentProfiles.Add(studentSubjectProfile2);
        bool isInitialLevelSet1 = studentProfileManager.IsInitialLevelSet(1,2);
        bool isInitialLevelSet2 = studentProfileManager.IsInitialLevelSet(2,1);
        bool isInitialLevelSet3 = studentProfileManager.IsInitialLevelSet(3,1);
        Assert.True(isInitialLevelSet1);
        Assert.True(isInitialLevelSet2);
        Assert.False(isInitialLevelSet3);

    }
    [Fact]
    public void StudentProfileManagerSetInitialAcademicLevelTest(){ 
        string _studentProfilesFileName = "StudentProfiles.txt";
        try{
            StudentProfileManager studentProfileManager = new StudentProfileManager();
            studentProfileManager.SetInitialAcademicLevel(1,2,AcademicLevel.beginner);
            if (!File.Exists(_studentProfilesFileName)) return;
            string jsonString = File.ReadAllText(_studentProfilesFileName);
            List<StudentSubjectProfile>? loadedStudentProfiles = JsonSerializer.Deserialize<List<StudentSubjectProfile>>(jsonString);
            Assert.NotNull(loadedStudentProfiles);
            Assert.Equal(1,loadedStudentProfiles[0].StudentId);
            Assert.Equal(2,loadedStudentProfiles[0].SubjectId);
            Assert.Equal(AcademicLevel.beginner,loadedStudentProfiles[0].CurrentLevel);
            Assert.Equal(0,loadedStudentProfiles[0].Progress);
        }
        finally {
            if (File.Exists(_studentProfilesFileName)) {
                File.Delete(_studentProfilesFileName);
            }
        }
    }
    [Fact]
    public void StudentProfileManagerHasMaximumAcademicLevelTest(){ 
        StudentProfileManager studentProfileManager = new StudentProfileManager();
        StudentSubjectProfile studentSubjectProfile1 = 
        new StudentSubjectProfile(1,2,AcademicLevel.beginner,50);
        StudentSubjectProfile studentSubjectProfile2 = 
        new StudentSubjectProfile(2,1,AcademicLevel.diploma,99);
        studentProfileManager.StudentProfiles.Add(studentSubjectProfile1);
        studentProfileManager.StudentProfiles.Add(studentSubjectProfile2);
        bool hasMaximumAcademicLevel1 = studentProfileManager.HasMaximumAcademicLevel(1,2);
        bool hasMaximumAcademicLevel2 = studentProfileManager.HasMaximumAcademicLevel(2,1);
        Assert.False(hasMaximumAcademicLevel1);
        Assert.True(hasMaximumAcademicLevel2);
    }
    [Fact]
    public void StudentProfileManagerGetCurrentLevelProgressTest(){ 
        StudentProfileManager studentProfileManager = new StudentProfileManager();
        StudentSubjectProfile studentSubjectProfile1 = 
        new StudentSubjectProfile(1,2,AcademicLevel.beginner,50);
        StudentSubjectProfile studentSubjectProfile2 = 
        new StudentSubjectProfile(2,1,AcademicLevel.diploma,99);
        studentProfileManager.StudentProfiles.Add(studentSubjectProfile1);
        studentProfileManager.StudentProfiles.Add(studentSubjectProfile2);
        int studentCurrentLevelProgress1 = studentProfileManager.GetCurrentLevelProgress(1,2);
        int studentCurrentLevelProgress2 = studentProfileManager.GetCurrentLevelProgress(2,1);
        Assert.Equal(studentSubjectProfile1.Progress,studentCurrentLevelProgress1);
        Assert.Equal(studentSubjectProfile2.Progress,studentCurrentLevelProgress2);
    }
    [Fact]
    public void StudentProfileManagerPromoteStudentTest(){ 
        string _studentProfilesFileName = "StudentProfiles.txt";
        try{
            StudentProfileManager studentProfileManager = new StudentProfileManager();
            StudentSubjectProfile studentSubjectProfile = 
            new StudentSubjectProfile(1,2,AcademicLevel.beginner,50);
            studentProfileManager.StudentProfiles.Add(studentSubjectProfile);
            studentProfileManager.PromoteStudent(1,2);
            if (!File.Exists(_studentProfilesFileName)) return;
            string jsonString = File.ReadAllText(_studentProfilesFileName);
            List<StudentSubjectProfile>? loadedStudentProfiles = JsonSerializer.Deserialize<List<StudentSubjectProfile>>(jsonString);
            Assert.NotNull(loadedStudentProfiles);
            Assert.Equal(studentSubjectProfile.StudentId,loadedStudentProfiles[0].StudentId);
            Assert.Equal(studentSubjectProfile.SubjectId,loadedStudentProfiles[0].SubjectId);
            Assert.Equal(studentSubjectProfile.CurrentLevel,loadedStudentProfiles[0].CurrentLevel);
            Assert.Equal(studentSubjectProfile.Progress,loadedStudentProfiles[0].Progress);

        }
        finally {
            if (File.Exists(_studentProfilesFileName)) {
                File.Delete(_studentProfilesFileName);
            }
        }
    }

}   