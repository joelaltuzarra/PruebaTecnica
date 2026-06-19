namespace PruebaTecnica.Domain.Factories
{
    public static class LoanRequestFactory
    {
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