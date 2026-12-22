namespace JobMatch.Api.Models
{
    public class JobListing
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Company { get; set; } = "";
        public string City { get; set; } = "";
        public decimal? Salary { get; set; }
        public List<string> Requirements { get; set; } = new();
    }

}