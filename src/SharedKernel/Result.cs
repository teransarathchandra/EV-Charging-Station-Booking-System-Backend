using System.Diagnostics.CodeAnalysis;

namespace SharedKernel;

// Initializes a Result object indicating success status and associated error information

public class Result
{
    public Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None ||
            !isSuccess && error == Error.None)
        {
            throw new ArgumentException("Invalid error", nameof(error));
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public Error Error { get; }

    // Creates and returns a successful Result instance.

    public static Result Success() => new(true, Error.None);

    // Creates a successful Result object containing the specified value.

    public static Result<TValue> Success<TValue>(TValue value) =>
        new(value, true, Error.None);

    // Creates a failure result encapsulating the provided error

    public static Result Failure(Error error) => new(false, error);

    // Creates a failure result encapsulating the provided error.

    public static Result<TValue> Failure<TValue>(Error error) =>
        new(default, false, error);
}

public class Result<TValue> : Result
{
    private readonly TValue? _value;

    // Initializes a Result object with a value, success status, and error information.

    public Result(TValue? value, bool isSuccess, Error error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    [NotNull]
    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("The value of a failure result can't be accessed.");

    // Implicitly converts a nullable TValue to a Result<TValue> type

    public static implicit operator Result<TValue>(TValue? value) =>
        value is not null ? Success(value) : Failure<TValue>(Error.NullValue);

    // Creates a Result object representing a validation failure with the specified error

    public static Result<TValue> ValidationFailure(Error error) =>
        new(default, false, error);
}
