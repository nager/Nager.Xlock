namespace Nager.Xlock.Models
{
    public class ErrorDetail
    {
        public int Code { get; set; }
        public string Detail { get; set; }
        public string Title { get; set; }
        public int StatusCode { get; set; }

        public override string ToString()
        {
            return $"{this.Code} {this.Detail} {this.Title} {this.StatusCode}";
        }
    }
}
