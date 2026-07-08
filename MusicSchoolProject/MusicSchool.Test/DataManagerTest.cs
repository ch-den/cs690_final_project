namespace MusicSchool.Test;
using MusicSchool;
public class DataManagerTest{
    [Fact]
    public void DataManagerConstructorTest(){
        DataManager dataManager = new DataManager();
        Assert.NotNull(dataManager);
    }
    [Fact]
    public void DataManagerGetAvailableRoomsTest(){
        List<Room> allRooms = new List<Room>();
        List<int> busyRooms = new List<int>();
        Room room1 = new Room(1,"Room #1");
        Room room2 = new Room(2,"Room #2");
        Room room3 = new Room(3,"Room #3");
        Room room4 = new Room(4,"Room #4");
        Room room5 = new Room(5,"Room #5");
        allRooms.Add(room1);
        allRooms.Add(room2);
        allRooms.Add(room3);
        allRooms.Add(room4);
        allRooms.Add(room5);
        busyRooms.Add(room3.Id);
        busyRooms.Add(room4.Id);
        DataManager dataManager = new DataManager();
        List<Room> availableRooms = dataManager.GetAvailableRooms(allRooms,busyRooms);
        Assert.Equal(room1,availableRooms[0]);
        Assert.Equal(room2,availableRooms[1]);
        Assert.Equal(room5,availableRooms[2]);
    }
    [Fact]
    public void DataManagerGenerateFullAvailabilityTableTest(){
        DateOnly date = new DateOnly(2026,06,30);
        DataManager dataManager = new DataManager();
        Room room1 = new Room(1,"Room #1");
        Room room2 = new Room(2,"Room #2");
        Room room3 = new Room(3,"Room #3");
        Room room4 = new Room(4,"Room #4");
        Room room5 = new Room(5,"Room #5");
        dataManager.RoomManager.Rooms.Add(room1);
        dataManager.RoomManager.Rooms.Add(room2);
        dataManager.RoomManager.Rooms.Add(room3);
        dataManager.RoomManager.Rooms.Add(room4);
        dataManager.RoomManager.Rooms.Add(room5);
        ScheduledLesson scheduledLesson1 = new ScheduledLesson(date, TimeSlot.slot09,1,2,3,4,LessonStatus.schedulled);
        dataManager.Lessons.Lessons.Add(scheduledLesson1);
        TeacherQualificationRecord teacherQualificationRecord1 = new TeacherQualificationRecord(3,2);
        TeacherQualificationRecord teacherQualificationRecord2 = new TeacherQualificationRecord(4,2);
        TeacherQualificationRecord teacherQualificationRecord3 = new TeacherQualificationRecord(1,1);   
        dataManager.TeacherQualifications.teacherQualificationRecords.Add(teacherQualificationRecord1);
        dataManager.TeacherQualifications.teacherQualificationRecords.Add(teacherQualificationRecord2);
        dataManager.TeacherQualifications.teacherQualificationRecords.Add(teacherQualificationRecord3);
        Teacher teacher3 = new Teacher(3, "Teacher #3");
        Teacher teacher4 = new Teacher(4, "Teacher #4");
        Teacher teacher1 = new Teacher(1, "Teacher #1");
        dataManager.TeacherManager.Teachers.Add(teacher3);
        dataManager.TeacherManager.Teachers.Add(teacher4);
        dataManager.TeacherManager.Teachers.Add(teacher1);
        TeacherScheduleRecord teacherScheduleRecord1 = new TeacherScheduleRecord(date, TimeSlot.slot08, 1, true);
        TeacherScheduleRecord teacherScheduleRecord2 = new TeacherScheduleRecord(date, TimeSlot.slot09, 1, false);  
        TeacherScheduleRecord teacherScheduleRecord3 = new TeacherScheduleRecord(date, TimeSlot.slot08, 3, true);
        TeacherScheduleRecord teacherScheduleRecord4 = new TeacherScheduleRecord(date, TimeSlot.slot09, 3, true);   
        TeacherScheduleRecord teacherScheduleRecord5 = new TeacherScheduleRecord(date, TimeSlot.slot08, 4, true);
        TeacherScheduleRecord teacherScheduleRecord6 = new TeacherScheduleRecord(date, TimeSlot.slot09, 4, false);     
        dataManager.ScheduleTable.ScheduleTable.Add(teacherScheduleRecord1);
        dataManager.ScheduleTable.ScheduleTable.Add(teacherScheduleRecord2);
        dataManager.ScheduleTable.ScheduleTable.Add(teacherScheduleRecord3);
        dataManager.ScheduleTable.ScheduleTable.Add(teacherScheduleRecord4);
        dataManager.ScheduleTable.ScheduleTable.Add(teacherScheduleRecord5);
        dataManager.ScheduleTable.ScheduleTable.Add(teacherScheduleRecord6);
        List<AvailableTimeSlotData> fullAvailabilityTable = dataManager.GenerateFullAvailabilityTable(date,2,1);
        Assert.NotNull(fullAvailabilityTable);
        Assert.Equal(TimeSlot.slot08,fullAvailabilityTable[0].TimeSlot);
    }
}