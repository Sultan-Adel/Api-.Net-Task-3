namespace TaskManagement.Core.Exceptions;

public class BusinessValidationException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public BusinessValidationException(IEnumerable<string> errors)
        : base(string.Join(" ", errors))
    {
        Errors = errors.ToList();
    }
}
