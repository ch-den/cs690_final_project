namespace MusicSchool;

public class StudentMenuUI
{
    public Student? Student { get; }
    public bool IsCreationTrigger { get; }
    public string DisplayText { get; }
    public StudentMenuUI(Student student){
        Student = student;
        IsCreationTrigger = false;
        DisplayText = student.Name;
    }
    public StudentMenuUI(string actionText){
        Student = null;
        IsCreationTrigger = true;
        DisplayText = actionText;
    }
}