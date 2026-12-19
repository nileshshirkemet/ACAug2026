namespace ServerApp.Endpoints.Resources;

public record struct OrderEntry(string CustomerId, int ProductNo, int Quantity, int? OrderNo);
