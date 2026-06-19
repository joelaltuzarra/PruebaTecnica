namespace PruebaTecnica.Domain
{
    public class LoanRequest
    {
        public long Id { get; private set; }
        public decimal Amount { get; private set; }
        public int TermInMonths { get; private set; }
        public int State { get; private set; }
        public long UserId { get; private set; } // Reference to User

        private LoanRequest() { }

        internal LoanRequest(long userId, decimal amount, int termInMonths, int state = 0)
        {
            UserId = userId;
            Amount = amount;
            TermInMonths = termInMonths;
            State = state;
        }

        public void Approve()
        {
            State = 1; // 1 = Approved
        }

        public void Reject()
        {
            State = 2; // 2 = Rejected
        }
    }
}
