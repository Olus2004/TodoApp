namespace TodoApp.Application.ViewModels;

public record ResourceRequest(
    string ResourceName,
    short? ResourceType,
    string? Description,
    string? Location,
    int Quantity,
    short Status);

public record ResourceResponse(
    int ResourceId,
    string ResourceName,
    short? ResourceType,
    int Quantity,
    int AvailableQuantity,
    short Status);

