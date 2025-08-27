using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MenuHub.Api.Contracts;
using MenuHub.Api.Data;

namespace MenuHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenuController(AppDbContext db, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<MenuResponse>> Get([FromQuery] int restaurantId)
    {
        var rest = await db.Restaurants
            .Include(r => r.Categories).ThenInclude(c => c.Items)
            .FirstOrDefaultAsync(r => r.Id == restaurantId);
        if (rest == null) return NotFound();

        var cats = rest.Categories
            .OrderBy(c => c.DisplayOrder)
            .AsQueryable()
            .ProjectTo<MenuCategoryDto>(mapper.ConfigurationProvider)
            .ToList();

        return new MenuResponse(rest.Id, rest.Name, cats);
    }
}
