namespace MusicSchool.Test;
using MusicSchool;
using System.Text.Json;
public class RoomManagerTest{
    [Fact]
    public void RoomManagerConstructorTest(){
        RoomManager roomManager = new RoomManager();
        Assert.NotNull(roomManager);
    }
    [Fact]
    public void RoomManagerLoadRoomsTest(){
        string _roomFileName = "Rooms.txt";
        try{
            List<Room> rooms = new List<Room>();
            Room room = new Room(1, "Room #1");
            rooms.Add(room);
            var options = new JsonSerializerOptions {WriteIndented = true};
            string jsonString = JsonSerializer.Serialize(rooms, options);
            File.WriteAllText(_roomFileName , jsonString);
            RoomManager roomManager = new RoomManager();
            roomManager.LoadRooms();
            Assert.Equal(room.Id, roomManager.Rooms[0].Id);
            Assert.Equal(room.Name, roomManager.Rooms[0].Name);

        }
        finally {
            if (File.Exists(_roomFileName)) {
                File.Delete(_roomFileName);
            }
        }
    }
    [Fact]
    public void RoomManagerSaveRoomsTest(){
        string _roomFileName = "Rooms.txt";
        try{
            RoomManager roomManager = new RoomManager();
            Room room = new Room(1, "Room #1");
            roomManager.Rooms.Add(room);
            roomManager.SaveRooms();
            if (!File.Exists(_roomFileName)) return;
            string jsonString = File.ReadAllText(_roomFileName);
            List<Room>? loadedRooms = JsonSerializer.Deserialize<List<Room>>(jsonString);
            Assert.NotNull(loadedRooms);
            Assert.Equal(room.Id, loadedRooms[0].Id);
            Assert.Equal(room.Name, loadedRooms[0].Name);
        }
        finally {
            if (File.Exists(_roomFileName)) {
                File.Delete(_roomFileName);
            }
        }
    }
    [Fact]
    public void RoomManagerGetRoomByIdTest(){
       RoomManager roomManager = new RoomManager();
        Room room = new Room(1, "Room #1");
        roomManager.Rooms.Add(room);
        Room roomById = roomManager.GetRoomById(1);
        Assert.Equal(room,roomById);
    }
}