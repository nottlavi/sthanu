using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sthanu.Application.DTOs;
using Sthanu.Application.Interfaces;
using Sthanu.Domain.Entities;
using Sthanu.Domain.Enums;

namespace Sthanu.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ReservationController : ControllerBase
{
    private readonly IReservationService _reservationService;
    private readonly IUserService _userService;


    public ReservationController(IReservationService reservationService, IUserService userService)
    {
        _reservationService = reservationService;
        _userService = userService;
    }

    [HttpPost("reserve")]
    [Authorize]
    public async Task<IActionResult> ReserveAsync([FromBody] ReserveBloodRequest request)
    {
        var user = await GetCurrentUserAsync();

        if (user == null) return Unauthorized(new { message = "User not found." });

        try
        {
            var stat = await _reservationService.ReserveAsync(user.Id, request);

            return Ok(stat);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("available")]
    public async Task<IActionResult> GetStockAsync([FromQuery] Guid facilityId, [FromQuery] BloodGroup bloodGroup)
    {
        try
        {
            var stat = await _reservationService.GetAvailableUnitsAsync(facilityId, bloodGroup);

            return Ok(stat);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }

    }

    [HttpPost("confirm")]
    [Authorize]
    public async Task<IActionResult> ConfirmPickupAsync([FromBody] ReserveBloodRequest request, CancellationToken ct)
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return Unauthorized(new { message = "User not found." });

        try
        {
            var stat = await _reservationService.ConfirmPickupAsync(request.FacilityId, request.IncidentId, ct);
            if (!stat.Success) return BadRequest(stat);

            return Ok(stat);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private async Task<User?> GetCurrentUserAsync()
    {
        var phone = User.FindFirst("phone")?.Value ?? User.FindFirst(ClaimTypes.MobilePhone)?.Value;

        if (string.IsNullOrEmpty(phone)) return null;

        return await _userService.GetUserByPhoneAsync(phone);
    }
}