using Microsoft.AspNetCore.Mvc;

namespace DevOpsDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    // In-memory dummy store (persists across requests until pod restarts)
    private static readonly List<ReleaseItem> _items =
    [
        new(1, "DevOpsDemo.Api", "v1.0.0", "Deployed"),
        new(2, "AuthService.Api", "v2.1.0", "Pending"),
        new(3, "BillingWorker", "v1.4.2", "Healthy")
    ];

    // GET: api/items
    [HttpGet]
    public ActionResult<IEnumerable<ReleaseItem>> GetAll()
    {
        return Ok(_items);
    }

    // GET: api/items/1
    [HttpGet("{id:int}")]
    public ActionResult<ReleaseItem> GetById(int id)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        return item is null ? NotFound(new { message = $"Item {id} not found" }) : Ok(item);
    }

    // POST: api/items
    [HttpPost]
    public ActionResult<ReleaseItem> Create([FromBody] CreateItemRequest request)
    {
        var nextId = _items.Count > 0 ? _items.Max(x => x.Id) + 1 : 1;
        var newItem = new ReleaseItem(nextId, request.ServiceName, request.Version, request.Status ?? "New");
        _items.Add(newItem);

        return CreatedAtAction(nameof(GetById), new { id = newItem.Id }, newItem);
    }

    // PATCH: api/items/1
    [HttpPatch("{id:int}")]
    public ActionResult<ReleaseItem> PatchStatus(int id, [FromBody] PatchStatusRequest request)
    {
        var index = _items.FindIndex(x => x.Id == id);
        if (index == -1) return NotFound(new { message = $"Item {id} not found" });

        var updated = _items[index] with
        {
            Version = request.Version ?? _items[index].Version,
            Status = request.Status ?? _items[index].Status
        };
        _items[index] = updated;

        return Ok(updated);
    }

    // DELETE: api/items/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item is null) return NotFound(new { message = $"Item {id} not found" });

        _items.Remove(item);
        return NoContent();
    }
}

public record ReleaseItem(int Id, string ServiceName, string Version, string Status);
public record CreateItemRequest(string ServiceName, string Version, string? Status);
public record PatchStatusRequest(string? Version, string? Status);
