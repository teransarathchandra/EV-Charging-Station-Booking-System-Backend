using SharedKernel;

namespace Domain.Bookings;

public static class BookingErrors
{
    public static readonly Error Unauthorized = Error.Forbidden(
        "Bookings.Unauthorized",
        "You are not authorized to access this booking data");
}