namespace MusicSchool.Test;
using MusicSchool;
using System.Text.Json;

public class CashierTests{
    [Fact]
    public void CashierConstructorTest(){
        Cashier cashier = new Cashier();
        Assert.NotNull(cashier);
    }
    [Fact]
    public void CashierLoadPaymentTableTest(){
        string _paymentTableFileName = "PaymentTable.txt";
        try {
            List<StudentPaymentRecord> paymentTable = new List<StudentPaymentRecord>();
            StudentPaymentRecord studentPaymentRecord1 = new StudentPaymentRecord(1,6,2026);
            StudentPaymentRecord studentPaymentRecord2 = new StudentPaymentRecord(1,7,2026);
            paymentTable.Add(studentPaymentRecord1);
            paymentTable.Add(studentPaymentRecord2);
            
            var options = new JsonSerializerOptions {WriteIndented = true};
            string jsonString = JsonSerializer.Serialize(paymentTable, options);
            File.WriteAllText(_paymentTableFileName, jsonString);
            Cashier cashier = new Cashier();
            cashier.LoadPaymentTable();
            Assert.Equal(studentPaymentRecord1.StudentId, cashier.PaymentTable[0].StudentId);
            Assert.Equal(studentPaymentRecord1.Month, cashier.PaymentTable[0].Month);
            Assert.Equal(studentPaymentRecord1.Year, cashier.PaymentTable[0].Year);
            Assert.Equal(studentPaymentRecord2.StudentId, cashier.PaymentTable[1].StudentId);
            Assert.Equal(studentPaymentRecord2.Month, cashier.PaymentTable[1].Month);
            Assert.Equal(studentPaymentRecord2.Year, cashier.PaymentTable[1].Year);
        }
        finally {
            if (File.Exists(_paymentTableFileName)) {
                File.Delete(_paymentTableFileName);
            }
        }
    }
    [Fact]
    public void CashierSavePaymentTableTest(){
        string _paymentTableFileName = "PaymentTable.txt";
        try{
            StudentPaymentRecord studentPaymentRecord1 = new StudentPaymentRecord(1,6,2026);
            StudentPaymentRecord studentPaymentRecord2 = new StudentPaymentRecord(1,7,2026);
            Cashier cashier = new Cashier();
            cashier.PaymentTable.Add(studentPaymentRecord1);
            cashier.PaymentTable.Add(studentPaymentRecord2);
            cashier.SavePaymentTable();
            if (!File.Exists(_paymentTableFileName)) return;
            string jsonString = File.ReadAllText(_paymentTableFileName);
            List<StudentPaymentRecord>? loadedPaymentTable = JsonSerializer.Deserialize<List<StudentPaymentRecord>>(jsonString);
            Assert.NotNull(loadedPaymentTable);
            Assert.Equal(studentPaymentRecord1.StudentId, loadedPaymentTable[0].StudentId);
            Assert.Equal(studentPaymentRecord1.Month, loadedPaymentTable[0].Month);
            Assert.Equal(studentPaymentRecord1.Year, loadedPaymentTable[0].Year);
            Assert.Equal(studentPaymentRecord2.StudentId, loadedPaymentTable[1].StudentId);
            Assert.Equal(studentPaymentRecord2.Month, loadedPaymentTable[1].Month);
            Assert.Equal(studentPaymentRecord2.Year, loadedPaymentTable[1].Year);
        
        }
        finally {
            if (File.Exists(_paymentTableFileName)) {
                File.Delete(_paymentTableFileName);
            }
        }
    }
    [Fact]
    public void CashierIsAlreadyPaidTest (){
        Cashier cashier = new Cashier();
        StudentPaymentRecord studentPaymentRecord1 = new StudentPaymentRecord(1,6,2026);
        cashier.PaymentTable.Add(studentPaymentRecord1);
        bool isAlreadyPaid = cashier.IsAlreadyPaid(1,6,2026);
        Assert.True(isAlreadyPaid);
    }
    [Fact] 
    public void CashierRegisterPaymentTest(){
        string _paymentTableFileName = "PaymentTable.txt";
        try{
            Cashier cashier = new Cashier();
            cashier.RegisterPayment(1,6,2026);
            if (!File.Exists(_paymentTableFileName)) return;
            string jsonString = File.ReadAllText(_paymentTableFileName);
            List<StudentPaymentRecord>? loadedPaymentTable = JsonSerializer.Deserialize<List<StudentPaymentRecord>>(jsonString);  
            Assert.NotNull(loadedPaymentTable);
            Assert.Equal(1, loadedPaymentTable[0].StudentId);
            Assert.Equal(6, loadedPaymentTable[0].Month);
            Assert.Equal(2026, loadedPaymentTable[0].Year);
        }
        finally {
            if (File.Exists(_paymentTableFileName)) {
                File.Delete(_paymentTableFileName);
            }
        }
    }
}