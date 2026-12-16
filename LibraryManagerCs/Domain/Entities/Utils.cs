namespace LibraryManagerCs.Domain.Entities;

public static class Utils
{
    public static string GenerateId() => Guid.NewGuid().ToString(format:"N")[..7];
}