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

        public static LoanRequest CreateLoanRequest(long userId, decimal amount, int termInMonths)
        {
            if (userId <= 0)
                throw new ArgumentException("User Id is invalid", nameof(userId));
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero", nameof(amount));
            if (termInMonths <= 0)
                throw new ArgumentException("Term in months must be greater than zero", nameof(termInMonths));

            // Default State values can be handled here (e.g. 0 = Pending)
            return new LoanRequest(userId, amount, termInMonths, 0);
        }
    }
}
