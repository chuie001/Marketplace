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
    public class CustomersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private static readonly Cache<Guid, CustomerDTO> _cache = new(1000); //For Customers (10,000,000 total) top 0.01% most accessed customers in memory

        public CustomersController(AppDbContext context)
        {
            _context = context;
        }

        // Search customers by LastName or ID
        [HttpGet("{searchTerm}")]
        public async Task<IActionResult> Search(string searchTerm)
        {
            var query = _context.Customers.AsQueryable();

            if (Guid.TryParse(searchTerm, out var id))
            {
                query = query.Where(x => x.Id == id);
            }
            else
            {
                query = query.Where(x =>
                    EF.Functions.Like(x.LastName, $"{searchTerm}%"));
            }

            var result = await query
                .Select(x => new CustomerDTO
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName
                })
                .ToListAsync();

            return Ok(result);
        }

        // Get all customers with pagination
        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Min(pageSize, 100);

            var totalCount = await _context.Customers.CountAsync();

            // fetch page from DB (IDs and fields only)
            var pagedCustomers = await _context.Customers
                .AsNoTracking()
                .OrderBy(x => x.LastName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new { x.Id, x.FirstName, x.LastName })
                .ToListAsync();

            // check cache for each, store if missing
            var items = new List<CustomerDTO>();
            foreach (var c in pagedCustomers)
            {
                if (_cache.TryGet(c.Id, out var cached))
                {
                    items.Add(cached!);
                }
                else
                {
                    var dto = new CustomerDTO
                    {
                        Id = c.Id,
                        FirstName = c.FirstName,
                        LastName = c.LastName
                    };
                    _cache.Set(c.Id, dto);
                    items.Add(dto);
                }
            }

            //  return paged result
            return Ok(new PagedResult<CustomerDTO>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            });
        }
    }
}