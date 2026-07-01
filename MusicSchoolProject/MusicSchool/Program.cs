using MusicSchool;
internal class Program{
    static void Main(string[] args){
        DataManager dataManager = new DataManager();
        dataManager.LoadAllData();
        ConsoleUI theUI = new ConsoleUI(dataManager);
        theUI.RoleMenu();
    }   
}