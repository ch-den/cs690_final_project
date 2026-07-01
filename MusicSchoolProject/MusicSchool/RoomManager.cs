using System.Text.Json;
namespace MusicSchool;
public class RoomManager{
    public List<Room> Rooms { get;} = new List<Room>();
    private string _roomFileName = "Rooms.txt";
    public RoomManager(){
        }
    public void LoadRooms(){
        if (!File.Exists(_roomFileName)) return;
        string jsonString = File.ReadAllText(_roomFileName);
        if (!string.IsNullOrWhiteSpace(jsonString)){
            List<Room> loadedRooms = JsonSerializer.Deserialize<List<Room>>(jsonString);
            if (loadedRooms != null){
                Rooms.Clear();
                Rooms.AddRange(loadedRooms);
            }
        }
    }
    public void SaveRooms(){
        var options = new JsonSerializerOptions {WriteIndented = true};
        string jsonString = JsonSerializer.Serialize(Rooms, options);
        File.WriteAllText(_roomFileName, jsonString);
    }   
    public Room GetRoomById(int id){
    foreach (var room in Rooms){
        if (room.Id == id) return room;
    }
    return null;
    }
}