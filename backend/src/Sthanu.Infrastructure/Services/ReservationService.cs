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

    public Task<ReservationResponse> ReserveAsync(Guid userId, ReserveBloodRequest request, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public async Task<int> GetAvailableUnitsAsync(Guid facilityId, BloodGroup bloodGroup, CancellationToken ct = default)
    {
        var postStock = await _db.BloodUnits.FirstOrDefaultAsync(
            b => b.FacilityId == facilityId && b.BloodGroup == bloodGroup, ct);

        if (postStock == null || postStock.Quantity <= 0)
        {
            return 0;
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

        return Math.Max(0, postStock.Quantity - totalHeld);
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
