namespace Nager.Xlock.Models
{
    public class Lock
    {
        public string Key { get; set; }
        public long ElectricQuantity { get; set; }
        public string LockAlias { get; set; }
        public string LockMac { get; set; }
        public bool Admin { get; set; }
    }
}
