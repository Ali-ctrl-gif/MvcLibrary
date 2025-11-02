namespace MvcLibrary.Models
{
    public class Borrow
    {
        public int Id { get; set; }

        public int BookId {  get; set; }
        public string BookTitle { get; set; }

        public int MemberId {  get; set; }
        public string MemberName {  get; set; }

        public DateTime BorrowDate { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; }
        public DateTime ReturnDate { get; set; }

        public bool IsReturned {  get; set; }=false;
        public decimal Fine { get; set; } = 0;
    }
}
