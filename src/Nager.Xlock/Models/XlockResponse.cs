namespace Nager.Xlock.Models
{
    public class XlockResponse<T>
    {
        public XlockResponseStatus Status { get; set; }

        public string? StatusMessage { get; set; }

        public T? Data { get; set; }
    }
}
