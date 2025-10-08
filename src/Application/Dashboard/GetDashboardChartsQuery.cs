using Application.Abstractions.Messaging;

namespace Application.Dashboard;

public sealed record DailyTrendData(
    string Date,
    int Total,
    int Completed,
    int Cancelled);

public sealed record GetDailyBookingsTrendQuery(int Days = 14) : IQuery<IReadOnlyList<DailyTrendData>>;

public sealed record DistributionData(
    string Label,
    int Value);

public sealed record GetAcDcDistributionQuery(int Days = 7) : IQuery<IReadOnlyList<DistributionData>>;

public sealed record GetBookingStatusDistributionQuery : IQuery<IReadOnlyList<DistributionData>>;

public sealed record GetCancellationReasonsQuery(int Days = 30) : IQuery<IReadOnlyList<DistributionData>>;