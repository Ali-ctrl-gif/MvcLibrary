namespace MvcLibrary.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public DateTime JoinDate { get; set; } = DateTime.Now;
        public decimal FineAmount { get; set; } = 0;
    }
}
