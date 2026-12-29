using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using Sthanu.Application.DTOs;
using Sthanu.Application.Interfaces;
using Sthanu.Domain.Enums;
using Sthanu.Infrastructure.Persistence;

namespace Sthanu.Infrastructure.Services;

public class ReservationService : IReservationService
{
    private readonly ApplicationDbContext _db;
    private readonly IDatabase _redis;

    public ReservationService(ApplicationDbContext db, IConnectionMultiplexer redis)
    {
        _db = db;
        _redis = redis.GetDatabase();
    }

    public async Task<ReservationResponse> ReserveAsync(Guid userId, ReserveBloodRequest request, CancellationToken ct = default)
    {
        var incident = await _db.Incidents.FirstOrDefaultAsync(
            i => i.Id == request.IncidentId && i.UserId == userId, ct);

        if (incident == null || incident.Status != IncidentStatus.Active)
        {
            return new ReservationResponse(false, "Active incident not found.", null, null, null, 0, null, "Invalid");
        }

        if (incident.IncidentType != IncidentType.Blood || !incident.BloodGroup.HasValue)
        {
            return new ReservationResponse(false, "Blood group is required for blood reservation.", null, null, null, 0, null, "Invalid");
        }

        var facility = await _db.Facilities.FirstOrDefaultAsync(f => f.Id == request.FacilityId, ct);
        if (facility == null)
        {
            return new ReservationResponse(false, "Facility not found.", null, null, null, 0, null, "Invalid");
        }

        var bloodGroup = incident.BloodGroup.Value;
        var requestedUnits = incident.UnitsRequired ?? 1;
        var stock = await GetAvailableUnitsAsync(facility.Id, bloodGroup, ct);
        var available = stock.Available;

        if (available <= 0)
        {
            return new ReservationResponse(false, "No units currently available at this facility.", facility.Id, facility.FacilityName, bloodGroup, 0, null, "Unavailable");
        }

        var unitsToHold = Math.Min(requestedUnits, available);
        var ttl = TimeSpan.FromMinutes(20);
        var expiresAt = DateTime.UtcNow.Add(ttl);

        await _redis.StringSetAsync(HoldKey(facility.Id, bloodGroup, incident.Id.ToString()), unitsToHold, ttl);
        await _redis.SetAddAsync(IndexKey(facility.Id, bloodGroup), incident.Id.ToString());

        return new ReservationResponse(
            true,
            $"Reserved {unitsToHold} unit(s) for 20 minutes.",
            facility.Id,
            facility.FacilityName,
            bloodGroup,
            unitsToHold,
            expiresAt,
            "Active"
        );
    }


    public async Task<StockAvailabilityResponse> GetAvailableUnitsAsync(Guid facilityId, BloodGroup bloodGroup, CancellationToken ct = default)
    {
        var postStock = await _db.BloodUnits.FirstOrDefaultAsync(
            b => b.FacilityId == facilityId && b.BloodGroup == bloodGroup, ct);

        if (postStock == null || postStock.Quantity <= 0)
        {
            return new StockAvailabilityResponse(0, 0, 0);
        }

        var activeIds = await _redis.SetMembersAsync(IndexKey(facilityId, bloodGroup));
        var totalHeld = 0;

        foreach (var id in activeIds)
        {
            var holdValue = await _redis.StringGetAsync(HoldKey(facilityId, bloodGroup, id.ToString()));
            if (!holdValue.HasValue)
            {
                await _redis.SetRemoveAsync(IndexKey(facilityId, bloodGroup), id);
                continue;
            }

            if (int.TryParse(holdValue.ToString(), out var heldUnits))
            {
                totalHeld += heldUnits;
            }
        }

        var available = Math.Max(0, postStock.Quantity - totalHeld);
        return new StockAvailabilityResponse(postStock.Quantity, totalHeld, available);
    }

    public Task<ReservationResponse> ConfirmPickupAsync(Guid facilityId, Guid incidentId, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<ReservationResponse> ReleaseAsync(Guid userId, Guid incidentId, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<ReservationResponse> PreemptAndRebookAsync(Guid facilityId, Guid incidentId, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    private static string HoldKey(Guid facilityId, BloodGroup bloodGroup, string incidentId) =>
        $"reserve:{facilityId}:{bloodGroup}:{incidentId}";

    private static string IndexKey(Guid facilityId, BloodGroup bloodGroup) =>
        $"holds:{facilityId}:{bloodGroup}";
}
