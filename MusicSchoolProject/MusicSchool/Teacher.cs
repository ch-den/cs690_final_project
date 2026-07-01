namespace MusicSchool;
public class Teacher{
    public int Id { get; init; }
    public string Name{ get;init; }
    public Teacher(int id, string name){
        Id = id;
        Name = name;
    }
}