using LibraryManagerCs.Domain.Entities;

namespace LibraryManagerCs.Repositories.Interfaces;

public interface ILoanRepository
{
    public Loan? GetById(string loanId);
    public List<Loan> GetAll();
    public void Add(Loan loan);
    public List<Loan> GetByMember(string memberId);
    public List<Loan> GetByBook(string bookId);
    public List<Loan> GetActiveLoans();
    public List<Loan> GetPastLoans();

}