namespace MusicSchool.Test;
using MusicSchool;
public class RoomsTest{
    [Fact]
    public void RoomTestConstructorTest(){
        Room room = new Room(1,"Room #1");
        Assert.NotNull(room);
        Assert.Equal(1,room.Id);
        Assert.Equal("Room #1",room.Name);
    }
}
