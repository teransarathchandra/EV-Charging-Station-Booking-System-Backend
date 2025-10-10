namespace SharedKernel;

public sealed record ValidationError : Error
{
    public ValidationError(Error[] errors)
        : base(
            "Validation.General",
            "One or more validation errors occurred",
            ErrorType.Validation)
    {
        Errors = errors;
    }

    public Error[] Errors { get; }

    // Creates a ValidationError object from a collection of Result objects indicating validation issues

    public static ValidationError FromResults(IEnumerable<Result> results) =>
        // Selects and processes results that are failures from the collection
        new(results.Where(r => r.IsFailure).Select(r => r.Error).ToArray());
}
