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
        return [.. dtos.Select(ToDomain)];
    }

    private Loan ToDomain(LoanStorageDto dto)
    {
        Book book = _bookRepository.GetById(dto.BookId)
                    ?? throw new InvalidDataException($"The book '{dto.BookId}' referenced in the loan '{dto.Id}' does not exist.");

        Member member = _memberRepository.GetById(dto.MemberId)
                        ?? throw new InvalidDataException($"The member '{dto.MemberId}' referenced in the loan '{dto.Id}' does not exist.");

        return new Loan(dto.Id, book, member, dto.Type, dto.StartDate, dto.DueDate, dto.ReturnDate, dto.Status);
    }
    
    private void SaveChanges()
    {
        List<LoanStorageDto> dtos = [.. _loans.Select(ToStorageDto)];
        _fileManager.WriteFile(_filePath, dtos);
    }
    
    private static LoanStorageDto ToStorageDto(Loan l) =>
        new(l.Id, l.Book.Id, l.Member.Id, l.Type, l.StartDate, l.DueDate, l.ReturnDate, l.Status);
    
    public void Add(Loan loan)
    {
        _loans.Add(loan);
        SaveChanges();
    }
    
    public bool Exists(string loanId) => _loans.Exists(l => l.Id == loanId);

    public Loan? GetById(string loanId) => _loans.FirstOrDefault(l => l.Id == loanId);

    public List<Loan> GetAll() => [.. _loans];

    public List<Loan> GetByMember(string memberId) => [.. _loans.Where(l => l.Member.Id == memberId)];

    public List<Loan> GetByBook(string bookId) => [.. _loans.Where(l => l.Book.Id == bookId)];

    public List<Loan> GetActiveLoans() => [.. _loans.Where(l => l.Status.Equals(LoanStatus.Active))];

    public List<Loan> GetPastLoans() => [.. _loans.Where(l => l.IsOverDue())];
}