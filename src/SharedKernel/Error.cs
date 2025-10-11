namespace SharedKernel;

public record Error
{
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);
    public static readonly Error NullValue = new(
        "General.Null",
        "Null value was provided",
        ErrorType.Failure);

    // Initializes a new Error instance with specified code, description, and type

    public Error(string code, string description, ErrorType type)
    {
        Code = code;
        Description = description;
        Type = type;
    }

    public string Code { get; }

    public string Description { get; }

    public ErrorType Type { get; }

    // Creates an Error object representing a failure with specified code and description

    public static Error Failure(string code, string description) =>
        new(code, description, ErrorType.Failure);

    // Creates an Error object representing a "not found" error with specified code and description

    public static Error NotFound(string code, string description) =>
        new(code, description, ErrorType.NotFound);

    // Creates an Error object representing a problem with the specified code and description

    public static Error Problem(string code, string description) =>
        new(code, description, ErrorType.Problem);

    // Creates an Error object representing a conflict with the specified code and description

    public static Error Conflict(string code, string description) =>
        new(code, description, ErrorType.Conflict);
    
    // Creates an Error object representing a forbidden access error with specified code and description
    
    public static Error Forbidden(string code, string description) =>
        new(code, description, ErrorType.Conflict);
    
}
