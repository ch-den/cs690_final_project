namespace MusicSchool;

public static class TimeSlotExtensions{
    public static string ToTimeString(this TimeSlot slot){
        string name = slot.ToString();
        string hour = name.Substring(4); 
        return $"{hour}:00-{hour}:59";
    }
}