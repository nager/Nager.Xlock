namespace Nager.Xlock.Models
{
    public class LockRecord
    {
        public long ElectricQuantity { get; set; }
        public string Password { get; set; }
        public XlockRecord? XlockRecord { get; set; }
        public string RecordType { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int KeyId { get; set; }
        public int RecordCode { get; set; }
        public long OperateDate { get; set; }
    }
}
