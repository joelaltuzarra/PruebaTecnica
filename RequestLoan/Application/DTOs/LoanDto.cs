namespace PruebaTecnica.Application.DTOs
{
    public class LoanDto
    {
        public long Id { get; set; }
        public decimal Amount { get; set; }
        public int TermInMonths { get; set; }
        public string State { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
    }
}