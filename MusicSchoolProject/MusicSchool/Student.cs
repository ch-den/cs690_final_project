namespace MusicSchool;
public class Student{
    public int Id { get; init; }
    public string Name{ get;init; }
    public Student(int id, string name){
        Id = id;
        Name = name;
    }
}