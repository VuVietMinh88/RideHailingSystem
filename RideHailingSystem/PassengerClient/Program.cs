using System.Net.Http.Json;

var apiBaseUrl = args.Length > 0 ? args[0] : "http://localhost:5000";

using var http = new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl)
};

// 1. Gọi GET để xem danh sách tài xế khả dụng
var drivers = await http.GetFromJsonAsync<List<Driver>>("/drivers/available");
Console.WriteLine("Danh sach tai xe dang kha dung:");
foreach (var driver in drivers ?? new List<Driver>())
{
    Console.WriteLine($"- {driver.Id}: {driver.FullName} ({driver.VehiclePlate})");
}

// 2. Gọi POST để gửi yêu cầu đặt chuyến xe
var request = new CreateTripRequest(
    PassengerId: "P001",
    PickupLocation: "Dai hoc Bach Khoa",
    DropoffLocation: "Ho Guom");

var response = await http.PostAsJsonAsync("/trips", request);
response.EnsureSuccessStatusCode();

var result = await response.Content.ReadFromJsonAsync<TripResult>();
Console.WriteLine();
Console.WriteLine($"Da tao chuyen xe thanh cong. Ma chuyen: {result?.Id}");
Console.WriteLine($"Trang thai ban dau: {result?.Status}");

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