using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoGameApi.Data;

namespace VideoGameApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoGameController : ControllerBase
    {
        private readonly VideoGameDbContext _context;
        public VideoGameController(VideoGameDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<VideoGame>>> GetAllAsync()
        {
            var games = await _context.VideoGames.ToListAsync();
            return Ok(games);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VideoGame>> GetByIdAsync(int id)
        {
            var game = await _context.VideoGames.FindAsync(id);
            if (game is null) return NotFound();
            return Ok(game);

        }

        [HttpPost]
        public async Task<ActionResult<VideoGame>> AddVideoGameAsync(VideoGame videoGame)
        {
            if (videoGame is null) return BadRequest();
            _context.VideoGames.Add(videoGame);
            await _context.SaveChangesAsync();

            return Ok("Inserted");
        }
    }
}
