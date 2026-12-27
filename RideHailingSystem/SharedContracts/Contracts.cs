namespace SharedContracts;

public static class TripStatuses
{
    public const string Requested = "Requested";
    public const string Matched = "Matched";
    public const string InProgress = "InProgress";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All =
    [
        Requested, Matched, InProgress, Completed, Cancelled
    ];
}

// DTO đầu vào
public sealed record CreateTripRequest(
    string PassengerId,
    string PickupLocation,
    string DropoffLocation);

public sealed record UpdateTripStatusRequest(
    string Status);

// DTO phản hồi
public sealed record TripResponse(
    Guid Id,
    string PassengerId,
    string? DriverId,
    string PickupLocation,
    string DropoffLocation,
    string Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record DriverResponse(
    string Id,
    string FullName,
    string VehiclePlate,
    bool IsAvailable);

public sealed record ApiError(
    string Code,
    string Message);