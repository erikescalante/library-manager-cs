using LibraryManagerCs.Domain.Enums;
using LibraryManagerCs.Domain.Helpers;

namespace LibraryManagerCs.Domain.Entities;

public class Loan
{
    /**** PROPERTIES ****/
    public string Id { get; private set; }
    public Book Book { get; private set; }
    public Member Member { get; private set; }
    public LoanType Type { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime DueDate { get; private set; }
    public DateTime? ReturnDate { get; private set; }
    public LoanStatus Status { get; private set; }
    
    /**** CONSTRUCTORS ****/
    
    // ! Constructor to create a new loan
    public Loan(Book book, Member member, LoanType type, DateTime dueDate)
    {
        Id = Utils.GenerateId();
        Book = book;
        Member = member;
        Type = type;
        StartDate = DateTime.Now;
        DueDate = dueDate;
        Status = LoanStatus.Active;
    }
    
    // ! Constructor to 'rehydrate' from persistence (JSON file)
    public Loan(string id, Book book, Member member, LoanType type, DateTime startDate, DateTime dueDate, DateTime? returnDate, LoanStatus status)
    {
        Id = id;
        Book = book;
        Member = member;
        Type = type;
        StartDate = startDate;
        DueDate = dueDate;
        ReturnDate = returnDate;
        Status = status;
    }
    
    /**** METHODS ****/
    public bool IsOverDue() => Status.Equals(LoanStatus.Active) && DateTime.Now > DueDate;

    public void RegisterReturn(DateTime returnDate)
    {
        if (Status != LoanStatus.Active)
            throw new InvalidOperationException("El préstamo ya fue devuelto."); 
        
        ReturnDate = returnDate;
        Status = LoanStatus.Returned;
    }

}