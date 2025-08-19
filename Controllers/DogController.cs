using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FindDogApi.Models;
using FindDogApi.Data;

namespace FindDogApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DogController : ControllerBase
    {
        private readonly FindDogDbContext _context; //私有變數只有在class內部使用。readonly修飾符表示這個變數在初始化後不能被修改。_context是FindDogDbContext類型的實例，用於與資料庫溝通。

        public DogController(FindDogDbContext context) //建構函數，接受一個FindDogDbContext類型的參數context，並將其賦值給私有變數_context。
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Dog>>> GetDogs(
            [FromQuery] string? name,
            [FromQuery] string? breed,
            [FromQuery] string? location,
            [FromQuery] DateTime? from,   // 時間區間起
            [FromQuery] DateTime? to 
        )
        {
            var query = _context.Dogs.AsQueryable();

            if(!string.IsNullOrEmpty(name)){
                query = query.Where(d => d.Name == name);
            }
                    
            if (!string.IsNullOrWhiteSpace(breed))
                query = query.Where(d => d.Breed == breed);

            if (!string.IsNullOrWhiteSpace(location))
                query = query.Where(d => d.Location == location);

            if (from.HasValue) query = query.Where(d => d.Time >= from.Value);

            if (to.HasValue)   query = query.Where(d => d.Time <= to.Value);

            return Ok(await query.ToListAsync());
        }

        [HttpPost]
        public ActionResult<Dog> CreateDog([FromBody] DogCreateDto dto)
        {
            var dog = new Dog
                {
                    Name = dto.Name,
                    Breed = dto.Breed,
                    Feature = dto.Feature,
                    Location = dto.Location,
                    Time = dto.Time,
                    PhotoUrl = dto.PhotoUrl,
                    Note = dto.Note
                };
            _context.Dogs.Add(dog);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetDogs), new { id = dog.Id }, dog);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateDog(int id, [FromBody] DogUpdateDto dto)
        {

            var entity = await _context.Dogs.FindAsync(id);
            if(entity == null) return NotFound();

            entity.Name     = dto.Name;
            entity.Breed    = dto.Breed;
            entity.Feature  = dto.Feature;
            entity.Location = dto.Location;
            entity.Time     = dto.Time;
            entity.PhotoUrl = dto.PhotoUrl;
            entity.Note     = dto.Note;

            await _context.SaveChangesAsync();
            return NoContent(); // 204：更新成功但不回 body
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteDog(int id)
        {
            var entity = await _context.Dogs.FindAsync(id);
            if (entity == null) return NotFound();

            _context.Dogs.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}