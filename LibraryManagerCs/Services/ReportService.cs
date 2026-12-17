using LibraryManagerCs.Domain.DTOs;
using LibraryManagerCs.Domain.Entities;
using LibraryManagerCs.Repositories.Implementations;
using LibraryManagerCs.Repositories.Interfaces;

namespace LibraryManagerCs.Services;

public class ReportService
{
    /**** PROPERTIES ****/
    private IBookRepository BookRepository { get; } = new BookRepository();
    private IMemberRepository MemberRepository { get; } = new MemberRepository();
    private ILoanRepository LoanRepository { get; } = new LoanRepository();
    
    /**** METHODS ****/

    public List<Book> GetMostBorrowedBooks()
    {
        throw new NotImplementedException();
    }
    
    public List<Book> GetMostFrequentAuthors()
    {
        throw new NotImplementedException();
    }
    
    public List<Loan> GetLoansByMonths()
    {
        throw new NotImplementedException();
    }
    
    public List<Loan> GetLoansByGenre()
    {
        throw new NotImplementedException();
    }
    
    public void GetMemberStatistics()
    {
        throw new NotImplementedException();
    }
    
    public void GetLoanStatistics()
    {
        throw new NotImplementedException();
    }
}