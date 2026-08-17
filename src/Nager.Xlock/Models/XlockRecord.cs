namespace Nager.Xlock.Models
{
    public class XlockRecord
    {
        public string Before { get; set; }
        public string After { get; set; }
        public string Action { get; set; }
        public bool Remote { get; set; }
        public string Target { get; set; }
    }
}
