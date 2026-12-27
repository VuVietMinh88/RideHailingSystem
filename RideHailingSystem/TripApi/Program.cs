var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Dữ liệu tài xế mẫu lưu tạm trong bộ nhớ
var drivers = new[]
{
    new Driver("D001", "Le Van Tai", "29A-123.45", true),
    new Driver("D002", "Pham Van Minh", "30G-678.90", true),
    new Driver("D003", "Hoang Van Nam", "51H-999.99", false)
};

// 1. Endpoint kiểm tra dịch vụ đang chạy
app.MapGet("/", () => Results.Ok(new
{
    service = "TripApi",
    status = "running"
}));

// 2. Endpoint lấy danh sách tài xế đang khả dụng
app.MapGet("/drivers/available", () =>
{
    var availableDrivers = drivers.Where(d => d.IsAvailable).ToArray();
    return Results.Ok(availableDrivers);
});

// 3. Endpoint tạo yêu cầu chuyến xe cơ bản
app.MapPost("/trips", (CreateTripRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.PassengerId) ||
        string.IsNullOrWhiteSpace(request.PickupLocation) ||
        string.IsNullOrWhiteSpace(request.DropoffLocation))
    {
        return Results.BadRequest(new { message = "Thong tin dat chuyen khong hop le." });
    }

    var trip = new TripResult(
        Id: Guid.NewGuid(),
        PassengerId: request.PassengerId.Trim(),
        PickupLocation: request.PickupLocation.Trim(),
        DropoffLocation: request.DropoffLocation.Trim(),
        Status: "Requested",
        CreatedAt: DateTimeOffset.UtcNow);

    return Results.Created($"/trips/{trip.Id}", trip);
});

app.Run();

// Các kiểu dữ liệu trao đổi cơ bản
record Driver(string Id, string FullName, string VehiclePlate, bool IsAvailable);

record CreateTripRequest(
    string PassengerId,
    string PickupLocation,
    string DropoffLocation);

record TripResult(
    Guid Id,
    string PassengerId,
    string PickupLocation,
    string DropoffLocation,
    string Status,
    DateTimeOffset CreatedAt);