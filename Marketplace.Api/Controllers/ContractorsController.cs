using Marketplace.Application.Caching;
using Marketplace.Application.DTO;
using Marketplace.Domain.Entities;
using Marketplace.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContractorsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private static readonly Cache<Guid, ContractorDTO> _cache = new(1000); //For Contrators (100,000 total) top 1% most accessed contractors in memory

        public ContractorsController(AppDbContext context)
        {
            _context = context;
        }

        // Search contractors by name or ID
        [HttpGet("{searchTerm}")]
        public async Task<IActionResult> Search(string searchTerm)
        {
            var query = _context.Contractors.AsQueryable();

            if (Guid.TryParse(searchTerm, out var id))
            {
                query = query.Where(x => x.Id == id);
            }
            else
            {
                query = query.Where(x =>
                    EF.Functions.Like(x.Name, $"{searchTerm}%"));
            }

            var result = await query
                .Select(x => new Contractor
                {
                    Id = x.Id,
                    Name = x.Name,
                    Rating = x.Rating
                })
                .ToListAsync();

            return Ok(result);
        }

        // Get all contractors with pagination
        [HttpGet]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Min(pageSize, 100);

            var totalCount = await _context.Contractors.CountAsync();

            // Step 1 — fetch page from DB
            var pagedContractors = await _context.Contractors
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new { x.Id, x.Name, x.Rating })
                .ToListAsync();

            // Step 2 — check cache for each, store if missing
            var items = new List<ContractorDTO>();
            foreach (var c in pagedContractors)
            {
                if (_cache.TryGet(c.Id, out var cached))
                {
                    items.Add(cached!);
                }
                else
                {
                    var dto = new ContractorDTO
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Rating = c.Rating
                    };
                    _cache.Set(c.Id, dto);
                    items.Add(dto);
                }
            }

            // Step 3 — return paged result
            return Ok(new PagedResult<ContractorDTO>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            });
        }
    }
}