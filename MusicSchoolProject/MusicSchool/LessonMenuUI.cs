namespace MusicSchool;

public class LessonMenuUI{
    public ScheduledLesson? Lesson { get; }
    public bool IsCreationTrigger { get; }
    public string DisplayText { get; }
    public LessonMenuUI(ScheduledLesson lesson){
        Lesson = lesson;
        IsCreationTrigger = false;
        DisplayText = Lesson.TimeSlot.ToTimeString();
    }
    public LessonMenuUI(string actionText){
        Lesson = null;
        IsCreationTrigger = true;
        DisplayText = actionText;
    }
}