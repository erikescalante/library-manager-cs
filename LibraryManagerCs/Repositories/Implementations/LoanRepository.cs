using LibraryManagerCs.Domain.Entities;
using LibraryManagerCs.Domain.Enums;
using LibraryManagerCs.Persistence;
using LibraryManagerCs.Repositories.Interfaces;

namespace LibraryManagerCs.Repositories.Implementations;

public class LoanRepository : ILoanRepository
{
    /**** PROPERTIES ****/
    private readonly JsonFileManager _fileManager;
    private readonly string _filePath;
    private readonly IBookRepository _bookRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly List<Loan> _loans;

    /**** PRIVATE DTO FOR JSON ****/
    private record LoanStorageDto(
        string Id,
        string BookId,
        string MemberId,
        LoanType Type,
        DateTime StartDate,
        DateTime DueDate,
        DateTime? ReturnDate,
        LoanStatus Status
    );

    /**** CONSTRUCTOR ****/
    public LoanRepository(JsonFileManager fileManager, string filePath, IBookRepository bookRepository, IMemberRepository memberRepository)
    {
        _fileManager = fileManager;
        _filePath = filePath;
        _bookRepository = bookRepository;
        _memberRepository = memberRepository;
        _loans = Load();
    }
    
    /**** METHODS ****/
    private List<Loan> Load()
    {
        List<LoanStorageDto> dtos = _fileManager.ReadFile<LoanStorageDto>(_filePath);
        return dtos.Select(ToDomain).ToList();
    }

    private Loan ToDomain(LoanStorageDto dto)
    {
        Book book = _bookRepository.GetById(dto.BookId)
                    ?? throw new InvalidDataException($"The book '{dto.BookId}' referenced in the loan '{dto.Id}' does not exist.");

        Member member = _memberRepository.GetById(dto.MemberId)
                        ?? throw new InvalidDataException($"The member '{dto.MemberId}' referenced in the loan '{dto.Id}' does not exist.");

        return new Loan(dto.Id, book, member, dto.Type, dto.StartDate, dto.DueDate, dto.ReturnDate, dto.Status);
    }

    private static LoanStorageDto ToStorageDto(Loan l) =>
        new(l.Id, l.Book.Id, l.Member.Id, l.Type, l.StartDate, l.DueDate, l.ReturnDate, l.Status);
    
    public Loan? GetById(string loanId)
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