using System.Text.Json;
namespace MusicSchool;
public class Cashier{
    public List<StudentPaymentRecord> PaymentTable { get;} = new List<StudentPaymentRecord>();
    private string _paymentTableFileName = "PaymentTable.txt";
    public Cashier(){
        }
    public void LoadPaymentTable(){
        if (!File.Exists(_paymentTableFileName)) return;
        string jsonString = File.ReadAllText(_paymentTableFileName);
        if (!string.IsNullOrWhiteSpace(jsonString)){
            List<StudentPaymentRecord> loadedPaymentTable = JsonSerializer.Deserialize<List<StudentPaymentRecord>>(jsonString);
            if (loadedPaymentTable != null){
                PaymentTable.Clear();
                PaymentTable.AddRange(loadedPaymentTable);
            }
        }
    }
    public void SavePaymentTable(){
        var options = new JsonSerializerOptions {WriteIndented = true};
        string jsonString = JsonSerializer.Serialize(PaymentTable, options);
        File.WriteAllText(_paymentTableFileName, jsonString);
    }    
    public bool IsAlreadyPaid(int studentId, int month, int year){
        bool isAlreadyPaid = false;
        foreach (var studentPaymentRecord in PaymentTable){
            if(studentPaymentRecord.StudentId == studentId &&
            studentPaymentRecord.Month == month &&
            studentPaymentRecord.Year == year){
                isAlreadyPaid = true;
            }
        }
        return isAlreadyPaid;
    }
    public void RegisterPayment(int studentId, int month, int year){
        StudentPaymentRecord newStudentPaymentRecord = new StudentPaymentRecord(studentId, month, year);
        PaymentTable.Add(newStudentPaymentRecord);
        SavePaymentTable();
    }
    public StudentStatus GetStudentPaymentStatus(int studentId,DateOnly date){
        bool isAlreadyPaid = IsAlreadyPaid(studentId, date.Month, date.Year);
        if(isAlreadyPaid){
            return StudentStatus.current;
        } else {
            return StudentStatus.pendingPayment;
        }
    }
}