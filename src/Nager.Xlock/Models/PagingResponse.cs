namespace Nager.Xlock.Models
{
    public class PagingResponse<T>
    {
        public Dictionary<string, T>[]? Data { get; set; }
        public int Page { get; set; }
        public int Results { get; set; }
        public int Status { get; set; }
        public bool FinalPage { get; set; }
        public int ResultsLimit { get; set; }
    }
}
