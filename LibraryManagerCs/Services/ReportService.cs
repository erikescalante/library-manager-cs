using LibraryManagerCs.Domain.DTOs;
using LibraryManagerCs.Domain.Entities;
using LibraryManagerCs.Repositories.Implementations;
using LibraryManagerCs.Repositories.Interfaces;

namespace LibraryManagerCs.Services;

public class ReportService(IBookRepository bookRepository, IMemberRepository memberRepository, ILoanRepository loanRepository)
{
    /**** PROPERTIES ****/
    private IBookRepository BookRepository { get; } = bookRepository;
    private IMemberRepository MemberRepository { get; } = memberRepository;
    private ILoanRepository LoanRepository { get; } = loanRepository;
    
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