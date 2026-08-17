namespace Nager.Xlock.Models
{
    public class PinCreateRequest
    {
        public string LockId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;

        public long? StartTime { get; set; }
        public long? EndTime { get; set; }
    }
}
