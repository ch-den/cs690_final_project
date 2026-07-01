namespace MusicSchool;
using Spectre.Console;
public class ConsoleUI{
    private readonly DataManager _dataManager;
    public ConsoleUI(DataManager dataManager){
        _dataManager = dataManager;
    }
    public void RoleMenu(){
        var roleMenu = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Please select mode")
                    .AddChoices(new[] {
                        "Manager","Exit"
                        //"Manager","Teacher","Exit"
                    }));
        if(roleMenu == "Manager") {
            ShowManagerMenu();
        }else if (roleMenu == "Teacher"){

        }else if (roleMenu == "Exit") {
            return;
        }
    }
    private void ShowManagerMenu(){
        while (true){
            var managerMainMenu = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Please select action")
                        .AddChoices(new[] {
                            "Scheduling lessons","Schedule report", 
                            "Set teacher working time", "Adjust teacher working time","Exit"
                        }));
                if (managerMainMenu == "Scheduling lessons"){
                    ScheduleLesson();
                }else if (managerMainMenu == "Schedule report"){
                    ScheduleReport();
                }else if (managerMainMenu == "Set teacher working time"){
                    SetTeacherWorkingTime();
                }else if (managerMainMenu == "Adjust teacher working time"){
                    AdjustTeacherWorkingTime();
                }else if (managerMainMenu == "Exit"){
                    return;
                }
        }
    }
    
    private Student? SelectStudent(){
        var menuStudent = _dataManager.StudentManager.Students
                        .OrderBy(student => student.Name)
                        .Select(student => new StudentMenuUI(student))
                        .ToList();
        menuStudent.Add(new StudentMenuUI("Add new one"));
        menuStudent.Add(new StudentMenuUI("Back to menu"));
        var selectedMenuStudent = AnsiConsole.Prompt(
                    new SelectionPrompt<StudentMenuUI>()
                        .Title("Choose a student:")
                        .UseConverter(student => student.DisplayText)
                        .AddChoices(menuStudent));
        if (selectedMenuStudent.DisplayText == "Back to menu"){
            return null; 
        }
        if (selectedMenuStudent.IsCreationTrigger){
            string newName = AnsiConsole.Prompt(new TextPrompt<string>("Enter new student name:"));
            var action = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Do you want to save new student?")
                    .AddChoices(new[] { "Save and continue", "Discard and exit" }));
            if (action == "Save and continue"){        
                var newStudent = _dataManager.StudentManager.CreateStudent(newName);
                return newStudent;
            }else{
                AnsiConsole.MarkupLine("New student was not saved. Booking process cancelled.");
                return null;
            }
            
        }
        return selectedMenuStudent.Student;
    }
    private DateOnly SelectDate(){
        var prompt = new TextPrompt<DateOnly>("Enter date (yyyy-mm-dd):")
            .ValidationErrorMessage("[red]Invalid date format! Use yyyy-mm-dd[/]");    
        return AnsiConsole.Prompt(prompt);
    }
    private Subject SelectSubject(){
        var menuSubject = _dataManager.SubjectManager.Subjects.OrderBy(subject => subject.Name).ToList();
        return AnsiConsole.Prompt(
                    new SelectionPrompt<Subject>()
                        .Title("Choose a subject:")
                        .UseConverter(s => s.Name)
                        .AddChoices(menuSubject));
    }
    private void ProcessSlotAndBooking(Student student, DateOnly date, Subject subject, List<AvailableTimeSlotData> tableRows){
        var selectedRow = AnsiConsole.Prompt(
                        new SelectionPrompt<AvailableTimeSlotData>()
                            .Title("Choose time slot")
                            .UseConverter(row => 
                            {
                                List<string> names = new List<string>();
                                foreach (var t in row.Teachers){
                                    names.Add(t.Name);
                                }
                                string teachersStr = string.Join(", ", names);
                                return $"{row.TimeSlot.ToTimeString(),-15} | {teachersStr}";
                            })
                            .AddChoices(tableRows));
                    Console.WriteLine("Selected time slot: " +selectedRow.TimeSlot.ToTimeString());
        var selectedTeacher = AnsiConsole.Prompt(
            new SelectionPrompt<Teacher>()
                .Title($"Choose teacher for slot {selectedRow.TimeSlot.ToTimeString()}:")
                .UseConverter(teacher => teacher.Name)
                .AddChoices(selectedRow.Teachers));
        var action = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Do you want to save this lesson?")
                .AddChoices(new[] { "Confirm and book", "Discard and exit" }));
        if (action == "Confirm and book"){
            var newLesson = new ScheduledLesson(date,selectedRow.TimeSlot, student.Id, subject.Id, selectedTeacher.Id, selectedRow.Room.Id, LessonStatus.schedulled);
            _dataManager.Lessons.Lessons.Add(newLesson);
            _dataManager.Lessons.SaveLessons();
            AnsiConsole.MarkupLine("Successfully booked!");
        }
        else{
            AnsiConsole.MarkupLine("Booking process cancelled.");
        }
    }
    private void ScheduleLesson(){
        AnsiConsole.MarkupLine("Schedulling lesson");
        Student? selectedStudent = SelectStudent();
        if (selectedStudent == null) {
        return; 
        }
        AnsiConsole.MarkupLine($"Selected student: {selectedStudent.Name}");
        DateOnly selectedDate = SelectDate();
        AnsiConsole.MarkupLine($"Selected date: {selectedDate}");
        Subject selectedSubject = SelectSubject();
        AnsiConsole.MarkupLine($"Selected subject: {selectedSubject.Name}");
        var tableRows = _dataManager.GenerateFullAvailabilityTable(selectedDate, selectedSubject.Id, selectedStudent.Id);
        if (tableRows.Count == 0){
            AnsiConsole.MarkupLine("No available slots found for this date/subject.");
            AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Navigation:")
                .AddChoices(new[] { "Back to main menu" }));
            return; 
        }
        ProcessSlotAndBooking(selectedStudent, selectedDate, selectedSubject, tableRows);
        return;
    }
    private void SetTeacherWorkingTime(){
        AnsiConsole.MarkupLine($"Set teacher working time");
        Teacher? selectedTeacher = SelectTeacher();
        if (selectedTeacher == null) return;
        AnsiConsole.MarkupLine($"Selected teacher: {selectedTeacher.Name}");
        DateOnly selectedDate = SelectDate();
        TimeSlot selectedSlot = SelectTimeSlot();
        AnsiConsole.MarkupLine($"Selected time slot: {selectedSlot.ToTimeString()}");
        var action = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title($"Save working time for {selectedTeacher.Name} on {selectedDate} at {selectedSlot.ToTimeString()}?")
            .AddChoices(new[] { "Save", "Discard and exit" }));
        if (action == "Discard and exit"){
            AnsiConsole.MarkupLine("Changes discarded");
        return;
        }
        bool isDuplicate = _dataManager.ScheduleTable.IsWorkTimeAlreadyRegistered(selectedTeacher.Id, selectedDate, selectedSlot);
        if (isDuplicate){
            AnsiConsole.MarkupLine("This teacher is already scheduled for this time slot!");
        }else{
            var newTeacherScheduleRecord = new TeacherScheduleRecord(selectedDate, selectedSlot, selectedTeacher.Id, true);
            _dataManager.ScheduleTable.scheduleTable.Add(newTeacherScheduleRecord);
            _dataManager.ScheduleTable.SaveScheduleTable();
            AnsiConsole.MarkupLine("Teacher working time successfully saved!");
        }
    }
    private Teacher? SelectTeacher(){
        var teachers = _dataManager.TeacherManager.Teachers.OrderBy(teacher => teacher.Name).ToList();
        if (teachers.Count == 0){
            AnsiConsole.MarkupLine("No teachers available in the system");
            return null;
        }
        return AnsiConsole.Prompt(
            new SelectionPrompt<Teacher>()
                .Title("Choose a teacher:")
                .UseConverter(teacher => teacher.Name)
                .AddChoices(teachers));
    }
    private TimeSlot SelectTimeSlot(){
        var slots = (TimeSlot[])Enum.GetValues(typeof(TimeSlot));
        return AnsiConsole.Prompt(
            new SelectionPrompt<TimeSlot>()
                .Title("Choose a time slot:")
                .UseConverter(timeSlot => timeSlot.ToTimeString())
                .AddChoices(slots));
        }
    private void ScheduleReport(){
        AnsiConsole.MarkupLine($"ScheduleReport");
        DateOnly selectedDate = SelectDate();
        List<ScheduledLesson> daySchedule = _dataManager.Lessons.GetDaySchedule(selectedDate);
        if (daySchedule.Count == 0){
            AnsiConsole.MarkupLine($"No lessons scheduled for {selectedDate}.");
        }else{
            daySchedule.Sort((a, b) =>{
                                    int compareTime = a.TimeSlot.CompareTo(b.TimeSlot);
                                    if (compareTime != 0) return compareTime;
                                    int compareSubject = a.SubjectId.CompareTo(b.SubjectId);
                                    if (compareSubject != 0) return compareSubject;
                                    return a.RoomId.CompareTo(b.RoomId);
        });
            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.Title($"Schedule for {selectedDate}");
            table.AddColumn("Time Slot");
            table.AddColumn("Student");
            table.AddColumn("Teacher");
            table.AddColumn("Subject");
            table.AddColumn("Room");
            table.AddColumn("Status");
            foreach (var lesson in daySchedule){
                var studentName = _dataManager.StudentManager.GetStudentById(lesson.StudentId).Name;
                var teacherName = _dataManager.TeacherManager.GetTeacherById(lesson.TeacherId).Name;
                var subjectName = _dataManager.SubjectManager.GetSubjectById(lesson.SubjectId).Name;
                var roomName = _dataManager.RoomManager.GetRoomById(lesson.RoomId).Name;
                table.AddRow(
                    lesson.TimeSlot.ToTimeString(), 
                    studentName,
                    teacherName,
                    subjectName,
                    roomName,
                    lesson.LessonStatus.ToString());
            }
            AnsiConsole.Write(table);
            AnsiConsole.WriteLine();
        }
        AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("Navigation:")
            .AddChoices(new[] { "Back to main menu" }));
    }
    private void AdjustTeacherWorkingTime(){
        AnsiConsole.MarkupLine($"Adjust teacher working time");
        Teacher? selectedTeacher = SelectTeacher();
        if (selectedTeacher == null) return;
        AnsiConsole.MarkupLine($"Selected teacher: {selectedTeacher.Name}");
        DateOnly selectedDate = SelectDate();
        List<TeacherScheduleRecord> teacherDaySchedule = _dataManager.ScheduleTable.GetTeacherDaySchedule(selectedDate,selectedTeacher.Id);

        if (teacherDaySchedule.Count == 0){
            AnsiConsole.MarkupLine($"There are no established working time slots on the {selectedDate}");
            return;
        } 
        TeacherScheduleRecord selectedTeacherScheduledRecord = AnsiConsole.Prompt(
            new SelectionPrompt<TeacherScheduleRecord>()
            .Title("Choose a working time slot for cancellation:")
            .UseConverter(record => record.TimeSlot.ToTimeString())
            .AddChoices(teacherDaySchedule));
        var action = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title($"Adjust working time for {selectedTeacher.Name} on {selectedDate} at {selectedTeacherScheduledRecord.TimeSlot.ToTimeString()}. If there is a scheduled lesson for {selectedTeacher.Name} on {selectedDate} at {selectedTeacherScheduledRecord.TimeSlot.ToTimeString()}, it will be cancelled.")
            .AddChoices(new[] { "Save", "Discard and exit" }));
        if (action == "Discard and exit"){
            AnsiConsole.MarkupLine("Changes discarded");
            return;
        }    
        selectedTeacherScheduledRecord.MarkIsNotWorked();
        _dataManager.ScheduleTable.SaveScheduleTable();
        ScheduledLesson? lessonForTeacher = _dataManager.Lessons.GetLessonForTeacher(selectedDate,selectedTeacher.Id,selectedTeacherScheduledRecord.TimeSlot);      
        if (lessonForTeacher != null){
            lessonForTeacher.ChangesStatus(LessonStatus.cancelledTeacherAbsent);
            _dataManager.Lessons.SaveLessons();
        }
        AnsiConsole.MarkupLine($"The selected changes have been made successfully.");
    }
}
