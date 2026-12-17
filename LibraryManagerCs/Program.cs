using LibraryManagerCs.Domain.Entities;
using LibraryManagerCs.Persistence;

namespace LibraryManagerCs;

public static class Program
{
    private static void Main(string[] args)
    {
        List<Member> members =
        [
            new ReaderMember("01234567", "Satoru", "Gojo", "88-123-45", "preparatoria Jujutsu"),
            new ReaderMember("12345678", "Yuji", "Itadori", "88-234-56", "preparatoria Jujutsu"),
            new ReaderMember("23456789", "Megumi", "Fushiguro", "88-345-67", "preparatoria Jujutsu"),
            new ReaderMember("34567891", "Nobara", "Kugisaki", "88-456-78", "preparatoria Jujutsu")
        ];
        
        JsonFileManager.WriteFile<Member>("./Data/members.json", members);
        
    }
}
