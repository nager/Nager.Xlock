namespace Nager.Xlock.Models
{
    public class LockManageRequest
    {
        public string LockId { get; set; } = string.Empty;
        public string Operation { get; set; } = string.Empty;
        public string? Pin { get; set; }
        public string? Name { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
    }
}
