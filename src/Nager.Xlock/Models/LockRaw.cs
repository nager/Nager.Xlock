namespace Nager.Xlock.Models
{
    public class LockRaw
    {
        public long ElectricQuantity { get; set; }
        public string LockAlias { get; set; }
        public string LockMac { get; set; }
        public bool Admin { get; set; }
    }
}
