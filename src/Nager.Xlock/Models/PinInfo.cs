namespace Nager.Xlock.Models
{
    public class PinInfo
    {
        public string Creator { get; set; } = string.Empty;
        public bool Generated { get; set; }
        public long StartDate { get; set; }
        public long EndDate { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool Active { get; set; }
        public string TypeDescription { get; set; } = string.Empty;
        public int Type { get; set; }
        public string Value { get; set; } = string.Empty;

        public DateTimeOffset? StartDateTime
        {
            get
            {
                try
                {
                    return DateTimeOffset.FromUnixTimeMilliseconds(this.StartDate);
                }
                catch (ArgumentOutOfRangeException)
                {
                    return null;
                }
            }
        }

        public DateTimeOffset? EndDateTime
        {
            get
            {
                try
                {
                    return DateTimeOffset.FromUnixTimeMilliseconds(this.EndDate);
                }
                catch (ArgumentOutOfRangeException)
                {
                    return null;
                }
            }
        }
    }
}
