namespace MusicSchool;

public class DataManager{
    public RoomManager RoomManager { get; } = new RoomManager();
    public StudentManager StudentManager { get; } = new StudentManager();
    public SubjectManager SubjectManager { get; } = new SubjectManager();
    public TeacherManager TeacherManager { get; } = new TeacherManager();
    public TeacherQualifications TeacherQualifications { get; } = new TeacherQualifications();
    public Cashier Cashier { get; } = new Cashier();
    public Schedule Lessons { get; } = new Schedule();
    public StudentProfileManager StudentProfiles { get; } = new StudentProfileManager();
    public TeacherSchedule ScheduleTable { get; } = new TeacherSchedule();
    public DataManager(){

    }
    public void LoadAllData(){
        RoomManager.LoadRooms();
        StudentManager.LoadStudents();
        SubjectManager.LoadSubjects();
        TeacherManager.LoadTeachers();
        TeacherQualifications.LoadTeacherQualificationRecords();
        Cashier.LoadPaymentTable();
        Lessons.LoadLessons();
        StudentProfiles.LoadStudentProfiles();
        ScheduleTable.LoadScheduleTable();
    }
    public List<Room> GetAvailableRooms(List<Room> allRooms, List<int> busyRooms){
        List<Room> availableRooms = new List<Room>();
        foreach (var room in allRooms){
            bool isBusy = false;
            foreach (var busyRoom in busyRooms){
                if (room.Id == busyRoom){
                    isBusy = true;
                    break;
                }
            }
            if (!isBusy){
                availableRooms.Add(room);
            }
        }
        return availableRooms;
    }
    public List<AvailableTimeSlotData> GenerateFullAvailabilityTable(DateOnly date, int subjectId, int studentId){
        List<AvailableTimeSlotData> tableRows = new List<AvailableTimeSlotData>();
        var slots = (TimeSlot[])Enum.GetValues(typeof(TimeSlot));
        List<Room> rooms = RoomManager.Rooms;

        foreach (var slot in slots){
            if (Lessons.HasStudentLesson(date, slot, studentId)){
                continue; 
            }
            List<int> busyRoomIds = Lessons.GetBusyRoomsID(date, slot);
            List<Room> availableRooms = GetAvailableRooms(rooms, busyRoomIds);
            if (availableRooms.Count == 0) continue;
            List<int> busyTeacherIds = Lessons.GetBusyTeacherIds(date, slot);
            List<int> qualifiedTeacherIds = TeacherQualifications.GetTeacherIdsBySubject(subjectId);
            List<int> availableInSlotIds = ScheduleTable.GetAvailableTeacherIds(date, slot);
            List<Teacher> availableTeachers = new List<Teacher>();
            foreach (int id in qualifiedTeacherIds){
                if (availableInSlotIds.Contains(id) && !busyTeacherIds.Contains(id)){
                    Teacher? teacher = TeacherManager.GetTeacherById(id);
                    if (teacher != null){   
                    availableTeachers.Add(teacher);
                    }
                }
                
            }
            if (availableTeachers.Count == 0) continue;
            Room chosenRoom = availableRooms[0];
            AvailableTimeSlotData row = new AvailableTimeSlotData(slot, chosenRoom, availableTeachers);
            tableRows.Add(row);
        }
        return tableRows;
    }
    public List<int> GetStudentIdsForNonPaymentReport(int month, int year){
        List<int> studentIdsForNonPaymentReport = new List<int>();
        List<int> studentIdsWhoHaveScheduledLessons = Lessons.GetStudentIdsWhoHaveScheduledLessons(month,year);
        foreach(var studentId in studentIdsWhoHaveScheduledLessons){
            bool isAlreadyPaid = Cashier.IsAlreadyPaid(studentId, month, year);
            if(!isAlreadyPaid){
                studentIdsForNonPaymentReport.Add(studentId);
            }
        }
        return studentIdsForNonPaymentReport;
    }
    
}