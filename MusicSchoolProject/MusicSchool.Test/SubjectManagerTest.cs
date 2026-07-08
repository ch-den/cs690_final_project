namespace MusicSchool.Test;
using MusicSchool;
using System.Text.Json;
public class SubjectManagerTest{
    [Fact]
    public void SubjectManagerConstuctorTest(){
        SubjectManager subjectManager = new SubjectManager();
        Assert.NotNull(subjectManager);
    }
    [Fact]
    public void SubjectManagerLoadSubjectsTest(){
        string _subjectFileName = "Subjects.txt";
        
        try {
            List<Subject> subjects = new List<Subject>();
            Subject subject1 = new Subject(1, "Subject #1");
            Subject subject2 = new Subject(2, "Subject #2");
            subjects.Add(subject1);
            subjects.Add(subject2);
            var options = new JsonSerializerOptions {WriteIndented = true};
            string jsonString = JsonSerializer.Serialize(subjects, options);
            File.WriteAllText(_subjectFileName, jsonString);
            SubjectManager subjectManager = new SubjectManager();
            subjectManager.LoadSubjects();
            Assert.Equal(subject1.Id, subjectManager.Subjects[0].Id);
            Assert.Equal(subject1.Name, subjectManager.Subjects[0].Name);
            Assert.Equal(subject2.Id, subjectManager.Subjects[1].Id);
            Assert.Equal(subject2.Name, subjectManager.Subjects[1].Name);
        }
        finally {
            if (File.Exists(_subjectFileName)) {
                File.Delete(_subjectFileName);
            }
        }
    }
    [Fact]
    public void SubjectManagerSaveSubjectsTest(){
        string _subjectFileName = "Subjects.txt";   
        try{
            SubjectManager subjectManager = new SubjectManager();
            Subject subject1 = new Subject(1, "Subject #1");
            Subject subject2 = new Subject(2, "Subject #2");
            subjectManager.Subjects.Add(subject1);
            subjectManager.Subjects.Add(subject2);
            subjectManager.SaveSubjects();
            if (!File.Exists(_subjectFileName)) return;
            string jsonString = File.ReadAllText(_subjectFileName);
            List<Subject>? loadedSubjects = JsonSerializer.Deserialize<List<Subject>>(jsonString);
            Assert.NotNull(loadedSubjects);
            Assert.Equal(subject1.Id, loadedSubjects[0].Id);
            Assert.Equal(subject1.Name, loadedSubjects[0].Name);
            Assert.Equal(subject2.Id, loadedSubjects[1].Id);
            Assert.Equal(subject2.Name, loadedSubjects[1].Name);

        }
        finally {
            if (File.Exists(_subjectFileName)) {
                File.Delete(_subjectFileName);
            }
        }
    }
    [Fact]
    public void SubjectManagerGetSubjectByIdTest(){
        SubjectManager subjectManager = new SubjectManager();
        Subject subject1 = new Subject(1, "Subject #1");
        Subject subject2 = new Subject(2, "Subject #2");
        subjectManager.Subjects.Add(subject1);
        subjectManager.Subjects.Add(subject2);
        Subject? subjectById1 = subjectManager.GetSubjectById(1);
        Subject? subjectById2 = subjectManager.GetSubjectById(2);
        Assert.NotNull(subjectById1);
        Assert.NotNull(subjectById2);
        Assert.Equal(subject1,subjectById1);
        Assert.Equal(subject2,subjectById2);
    }
}