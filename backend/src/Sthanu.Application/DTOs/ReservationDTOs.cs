using Sthanu.Domain.Enums;

namespace Sthanu.Application.DTOs;

public record ReserveBloodRequest(
    Guid IncidentId,
    Guid FacilityId
);

public record ReservationResponse(
    bool Success,
    string Message,
    Guid? FacilityId,
    string? FacilityName,
    BloodGroup? BloodGroup,
    int UnitsReserved,
    DateTime? ExpiresAtUtc,
    string Status
);

public record StockAvailabilityResponse(
    int TotalStock,
    int CurrentlyLocked,
    int Available
);
