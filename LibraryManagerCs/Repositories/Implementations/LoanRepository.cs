using LibraryManagerCs.Domain.Entities;
using LibraryManagerCs.Persistence;
using LibraryManagerCs.Repositories.Interfaces;

namespace LibraryManagerCs.Repositories.Implementations;

public class LoanRepository : ILoanRepository
{
    /**** PROPERTIES ****/
    private List<Loan> Loans { get; } = [];
    private JsonFileManager FileManager { get; } = new JsonFileManager();
    
    /**** METHODS ****/
    public Loan GetById(string loanId)
    {
        throw new NotImplementedException();
    }

    public List<Loan> GetAll()
    {
        throw new NotImplementedException();
    }

    public void Add(Loan loan)
    {
        throw new NotImplementedException();
    }

    public List<Loan> GetByMember(string memberId)
    {
        throw new NotImplementedException();
    }

    public List<Loan> GetByBook(string bookId)
    {
        throw new NotImplementedException();
    }

    public List<Loan> GetActiveLoans()
    {
        throw new NotImplementedException();
    }

    public List<Loan> GetPastLoans()
    {
        throw new NotImplementedException();
    }
}