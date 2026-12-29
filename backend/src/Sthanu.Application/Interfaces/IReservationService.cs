using Sthanu.Application.DTOs;
using Sthanu.Domain.Enums;

namespace Sthanu.Application.Interfaces;

public interface IReservationService
{
    Task<ReservationResponse> ReserveAsync(Guid userId, ReserveBloodRequest request, CancellationToken ct = default);

    Task<StockAvailabilityResponse> GetAvailableUnitsAsync(Guid facilityId, BloodGroup bloodGroup, CancellationToken ct = default);

    Task<ReservationResponse> ConfirmPickupAsync(Guid facilityId, Guid incidentId, CancellationToken ct = default);

    Task<ReservationResponse> ReleaseAsync(Guid userId, Guid incidentId, CancellationToken ct = default);

    Task<ReservationResponse> PreemptAndRebookAsync(Guid facilityId, Guid incidentId, CancellationToken ct = default);
}
