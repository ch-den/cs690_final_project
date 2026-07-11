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
                        "Manager","Teacher","Exit"
                    }));
        if(roleMenu == "Manager") {
            ShowManagerMenu();
        }else if (roleMenu == "Teacher"){
            ShowTeacherMenu();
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
                            "Scheduling lessons","Schedule report", "Set the student's initial level","Enter payment","Non-payment report","Promote student",
                            "Set teacher working time", "Adjust teacher working time","Exit"
                        }));
                if (managerMainMenu == "Scheduling lessons"){
                    ScheduleLesson();
                }else if (managerMainMenu == "Schedule report"){
                    ScheduleReport();
                }else if (managerMainMenu == "Set the student's initial level"){
                    SetTheStudentsInitialLevel(); 
                }else if (managerMainMenu == "Enter payment"){
                    EnterPayment();     
                }else if (managerMainMenu == "Non-payment report"){
                    GetNonPaymentReport();         
                }else if (managerMainMenu == "Promote student"){
                    PromoteStudent();       
                }else if (managerMainMenu == "Set teacher working time"){
                    SetTeacherWorkingTime();
                }else if (managerMainMenu == "Adjust teacher working time"){
                    AdjustTeacherWorkingTime();
                }else if (managerMainMenu == "Exit"){
                    return;
                }
        }
    }
    private void ShowTeacherMenu(){
        while(true){
            var managerTeacherMenu = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Please select action")
                        .AddChoices(new[] {
                            "Adjust student progress","Checking payment status and cancel scheduled lesson", 
                            "Exit"
                        }));
            if (managerTeacherMenu == "Adjust student progress"){
                AdjustStudentProgress();
            }else if (managerTeacherMenu == "Checking payment status and cancel scheduled lesson"){
                CheckPaymentStatus();

            }else if (managerTeacherMenu == "Exit"){
                return;
            }
        }
    }
    private void AdjustStudentProgress(){
        AnsiConsole.MarkupLine($"Adjust student progress");
        Student selectedStudent = SelectStudent();
        AnsiConsole.MarkupLine($"Selected student: {selectedStudent.Name}");
        Subject selectedSubject = SelectSubject();
        AnsiConsole.MarkupLine($"Selected subject: {selectedSubject.Name}");
        bool isInitialLevelSet = _dataManager.StudentProfiles.IsInitialLevelSet(selectedStudent.Id, selectedSubject.Id);
        if (!isInitialLevelSet){
            AnsiConsole.MarkupLine($"A level for {selectedSubject.Name} is not assigned.");
            AnsiConsole.MarkupLine($"First, set a initial level for {selectedSubject.Name}.Then you will be able to change progress");
            return;
        }
        int progress = EnterProgress();
        AnsiConsole.MarkupLine($"Progress: {progress}");
        List<string> options = new List<string>();
        options.Add("Save");
        options.Add("Exit without saving");
        string selectedAction = SelectSaveOrExit("Choose action", options);
        if (selectedAction == "Save"){
            _dataManager.StudentProfiles.UpdateProgress(selectedStudent.Id, selectedSubject.Id, progress);

        }

    }
    
    private Student? SelectStudentOrAddNewOne(){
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
            _dataManager.Lessons.AddNewOne(date,selectedRow.TimeSlot, student.Id, subject.Id, selectedTeacher.Id, selectedRow.Room.Id);
            AnsiConsole.MarkupLine("Successfully booked!");
        }
        else{
            AnsiConsole.MarkupLine("Booking process cancelled.");
        }
    }
    private void ScheduleLesson(){
        AnsiConsole.MarkupLine("Schedulling lesson");
        Student? selectedStudent = SelectStudentOrAddNewOne();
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
            _dataManager.ScheduleTable.AddNewOne(selectedDate, selectedSlot, selectedTeacher.Id);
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
        _dataManager.ScheduleTable.MarkIsNotWorked(selectedTeacherScheduledRecord);
        ScheduledLesson? lessonForTeacher = _dataManager.Lessons.GetLessonForTeacher(selectedDate,selectedTeacher.Id,selectedTeacherScheduledRecord.TimeSlot);      
        if (lessonForTeacher != null){
            _dataManager.Lessons.ChangeStatusToCancelledAbsentTeacher(lessonForTeacher);
        }
        AnsiConsole.MarkupLine($"The selected changes have been made successfully.");
    }
    private Student SelectStudent(){
        var menuSubject = _dataManager.StudentManager.Students.OrderBy(student => student.Name).ToList();
        return AnsiConsole.Prompt(
                    new SelectionPrompt<Student>()
                        .Title("Choose a student:")
                        .UseConverter(s => s.Name)
                        .AddChoices(menuSubject));
    }
    private int EnterProgress(){
        return AnsiConsole.Prompt(
            new TextPrompt<int>("Enter progress (0-100):")
            .ValidationErrorMessage("Please type a number from 0 to 100")
            .Validate(value => value switch{
            < 0 => ValidationResult.Error("[red]Progress can't be less then 0[/]"),
            > 100 => ValidationResult.Error("[red]Progress can't be more 100[/]"),
            _ => ValidationResult.Success(),
        }));
    }
    private string SelectSaveOrExit(string title, List<string> options){
        return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title(title)
                .AddChoices(options));
    }public void SetTheStudentsInitialLevel(){
        AnsiConsole.MarkupLine($"Set the student's initial level");
        Student selectedStudent = SelectStudent();
        AnsiConsole.MarkupLine($"Selected student: {selectedStudent.Name}");
        Subject selectedSubject = SelectSubject();
        AnsiConsole.MarkupLine($"Selected subject: {selectedSubject.Name}");
        bool isInitialLevelSet = _dataManager.StudentProfiles.IsInitialLevelSet(selectedStudent.Id, selectedSubject.Id);
        if (isInitialLevelSet){
            AnsiConsole.MarkupLine($"Can't be set the student's initial level");
            AnsiConsole.MarkupLine($"The student's initial level has already been set");
            return;
        }
        AcademicLevel selectedAcademicLevel = SelectAcademicLevel();
        AnsiConsole.MarkupLine($"Selected academic level: {selectedAcademicLevel.ToString()}");
        List<string> options = new List<string>();
        options.Add("Save");
        options.Add("Exit without saving");
        string selectedAction = SelectSaveOrExit("Choose action", options);
        if (selectedAction == "Save"){
            _dataManager.StudentProfiles.SetInitialAcademicLevel(selectedStudent.Id, selectedSubject.Id,selectedAcademicLevel);
        }
    }
    public AcademicLevel SelectAcademicLevel(){
        var academicLevels = (AcademicLevel[])Enum.GetValues(typeof(AcademicLevel));
        return AnsiConsole.Prompt(
            new SelectionPrompt<AcademicLevel>()
                .Title("Choose an academic level:")
                .UseConverter(al => al.ToString())
                .AddChoices(academicLevels));
    }
    public void PromoteStudent(){
        AnsiConsole.MarkupLine($"Promote student");
        Student selectedStudent = SelectStudent();
        AnsiConsole.MarkupLine($"Selected student: {selectedStudent.Name}");
        Subject selectedSubject = SelectSubject();
        AnsiConsole.MarkupLine($"Selected subject: {selectedSubject.Name}");
        bool isInitialLevelSet = _dataManager.StudentProfiles.IsInitialLevelSet(selectedStudent.Id, selectedSubject.Id);
        if (!isInitialLevelSet){
            AnsiConsole.MarkupLine($"Can't be promoted");
            AnsiConsole.MarkupLine($"The student has not been assigned initial level yet");
            return;
        }
        bool hasStudentMaximumAcademicLevel = _dataManager.StudentProfiles.HasMaximumAcademicLevel(selectedStudent.Id, selectedSubject.Id);
        if(hasStudentMaximumAcademicLevel){
            AnsiConsole.MarkupLine($"Can't be promoted");
            AnsiConsole.MarkupLine($"The student already has maximum academic level");
            return;
        }
        int getCurrentLevelProgress = _dataManager.StudentProfiles.GetCurrentLevelProgress(selectedStudent.Id, selectedSubject.Id);
        if (getCurrentLevelProgress < 100){
            AnsiConsole.MarkupLine($"Can't be promoted");
            AnsiConsole.MarkupLine($"The progress of current academic level is less than 100%");
            return;
        }
        List<string> options = new List<string>();
        options.Add("Save");
        options.Add("Exit without saving");
        string selectedAction = SelectSaveOrExit("Choose action", options);
        if (selectedAction == "Save"){
            _dataManager.StudentProfiles.PromoteStudent(selectedStudent.Id, selectedSubject.Id);
        }
    }
    public void EnterPayment(){
        AnsiConsole.MarkupLine($"Enter payment");
        Student selectedStudent = SelectStudent();
        AnsiConsole.MarkupLine($"Selected student: {selectedStudent.Name}");
        int selectedMonth = EnterMonth();
        AnsiConsole.MarkupLine($"Selected month: {selectedMonth}");
        int selectedYear = EnterYear();
        AnsiConsole.MarkupLine($"Selected year: {selectedYear}");
        bool isAlreadyPaid = _dataManager.Cashier.IsAlreadyPaid(selectedStudent.Id, selectedMonth, selectedYear);
        if (isAlreadyPaid){
            AnsiConsole.MarkupLine($"Payment in selected period is already paid");
            AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("Navigation:")
            .AddChoices(new[] { "Back to main menu" }));
            return;
        } 
        List<string> options = new List<string>();
        options.Add("Save");
        options.Add("Exit without saving");
        string selectedAction = SelectSaveOrExit("Choose action", options);
        if (selectedAction == "Save"){
            _dataManager.Cashier.RegisterPayment(selectedStudent.Id, selectedMonth, selectedYear);
        }
    }
    private int EnterMonth(){
        return AnsiConsole.Prompt(
            new TextPrompt<int>("Enter month (1-12):")
            .ValidationErrorMessage("Please type a number from 1 to 12")
            .Validate(value => value switch{
            < 1 => ValidationResult.Error("[red]Month can't be less then 1[/]"),
            > 12 => ValidationResult.Error("[red]Month can't be more 12[/]"),
            _ => ValidationResult.Success(),
        }));
    }
    private int EnterYear(){
        return AnsiConsole.Prompt(
            new TextPrompt<int>("Enter year (2026-2099):")
            .ValidationErrorMessage("Please type a number from 2026 to 2099")
            .Validate(value => value switch{
            < 2026 => ValidationResult.Error("[red]Year can't be less then 2026[/]"),
            > 2099 => ValidationResult.Error("[red]Year can't be more 2099[/]"),
            _ => ValidationResult.Success(),
        }));
    }
    public void GetNonPaymentReport(){
        AnsiConsole.MarkupLine("Non-payment report");
        int selectedMonth = EnterMonth();
        AnsiConsole.MarkupLine($"Selected month: {selectedMonth}");
        int selectedYear = EnterYear();
        AnsiConsole.MarkupLine($"Selected year: {selectedYear}");
        List<int> studentIdsForNonPaymentReport = _dataManager.GetStudentIdsForNonPaymentReport(selectedMonth,selectedYear);
        if(studentIdsForNonPaymentReport.Count == 0){
           AnsiConsole.MarkupLine("All students have paid their tuition fees for selected period");
           AnsiConsole.Prompt(
            new SelectionPrompt<string>()
            .Title("Navigation:")
            .AddChoices(new[] { "Back to main menu" })); 
            return;
        }
        AnsiConsole.MarkupLine("List of students who have lesson but have not paid");
        foreach(var studentId in studentIdsForNonPaymentReport){
            AnsiConsole.MarkupLine($"{_dataManager.StudentManager.GetStudentById(studentId).Name}");
        }
        AnsiConsole.Prompt(
            new SelectionPrompt<string>()
            .Title("Navigation:")
            .AddChoices(new[] { "Back to main menu" })); 
            return;
    }
    public void CheckPaymentStatus(){
        AnsiConsole.MarkupLine("Checking payment status and cancel scheduled lesson ");
         Teacher? selectedTeacher = SelectTeacher();
        if (selectedTeacher == null) return;
        AnsiConsole.MarkupLine($"Selected teacher: {selectedTeacher.Name}");
        DateOnly selectedDate = SelectDate();
        AnsiConsole.MarkupLine($"Selected date: {selectedDate}");
        List<ScheduledLesson> lessonsForTeacher = _dataManager.Lessons.GetLessonsForTeacher(selectedDate,selectedTeacher.Id);
        if(lessonsForTeacher.Count == 0){
            AnsiConsole.MarkupLine("There are no scheduled lesson on {selectedDate} for {selectedTeacher.Name} ");
            AnsiConsole.Prompt(
            new SelectionPrompt<string>()
            .Title("Navigation:")
            .AddChoices(new[] { "Back to main menu" })); 
            return;
        }
        ScheduledLesson? selectedLesson = SelectLessonOrExit(lessonsForTeacher);
        if(selectedLesson == null){
            return;
        }
        _dataManager.Lessons.ChangeStatusToCancelledNoPaymentDue(selectedLesson);
        AnsiConsole.MarkupLine("The selected lesson has been cancelled");
        AnsiConsole.Prompt(
            new SelectionPrompt<string>()
            .Title("Navigation:")
            .AddChoices(new[] { "Back to main menu" })); 
            return;


    }
    private ScheduledLesson? SelectLessonOrExit(List<ScheduledLesson> lessons){
        var menuLesson = lessons
                        .OrderBy(lesson => lesson.TimeSlot)
                        .Select(lesson => new LessonMenuUI(lesson))
                        .ToList();
        menuLesson.Add(new LessonMenuUI("Exit"));
        var selectedMenuLesson = AnsiConsole.Prompt(
                    new SelectionPrompt<LessonMenuUI>()
                        .Title("Choose a lesson for cancellation or choose 'Exit' to return 'Teacher menu':")
                        .UseConverter(item => 
                        {
                            if (item.DisplayText == "Exit" || item.Lesson == null)
                            {
                                return "Exit";
                            }
                            var lesson = item.Lesson;
                            var student = _dataManager.StudentManager.GetStudentById(lesson.StudentId);
                            var status = _dataManager.Cashier.GetStudentPaymentStatus(lesson.StudentId, lesson.Date); 

                            return $"{lesson.TimeSlot.ToTimeString()} {student.Name} {status}";
                        })
                        .AddChoices(menuLesson));
        if (selectedMenuLesson.DisplayText == "Exit"){
            return null; 
        }
        return selectedMenuLesson.Lesson;
    }

}
