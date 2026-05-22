using Microsoft.AspNetCore.Mvc;
using TrainingCenterAPI.Models;
using TrainingCenterAPI.Repositories;

namespace TrainingCenterAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public IActionResult FindAll(int? minCapacity, bool? hasProjector, bool? activeOnly)
    {
        var rooms = Data.Rooms.AsQueryable();

        if (minCapacity.HasValue)
            rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);

        if (hasProjector.HasValue)
            rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);

        if (activeOnly.HasValue)
            rooms = rooms.Where(r => r.IsActive == activeOnly.Value);

        return Ok(rooms.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult FindById(Guid id)
    {
        var room = Data.Rooms.FirstOrDefault(r => r.Id == id);
        return room is null ? NotFound() : Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult FindByBuildingCode(string buildingCode)
    {
        return Ok(Data.Rooms.Where(r => r.BuildingCode == buildingCode));
    }

    [HttpPost]
    public IActionResult Create([FromBody] Room room)
    {
        Data.Rooms.Add(room);
        return Created();
    }

    [HttpPut("{id}")]
    public IActionResult Update(Guid id, [FromBody] Room updatedRoom)
    {
        var room = Data.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null) return NotFound();

        room.Name = updatedRoom.Name;
        room.BuildingCode = updatedRoom.BuildingCode;
        room.Floor = updatedRoom.Floor;
        room.Capacity = updatedRoom.Capacity;
        room.HasProjector = updatedRoom.HasProjector;
        room.IsActive = updatedRoom.IsActive;

        return Ok();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        var room = Data.Rooms.FirstOrDefault(r => r.Id == id);

        if (room is not null && Data.Reservations.Any(r => r.RoomId == room.Id))
        {
            return BadRequest("Reservations for this room exists, cannot delete");
        }

        if (room is not null)
        {
            Data.Rooms.Remove(room);
        }

        return NoContent();
    }
}