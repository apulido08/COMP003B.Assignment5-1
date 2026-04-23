using COMP003B.Assignment5.Models;
using COMP003B.Assignment5.Data;
using Microsoft.AspNetCore.Mvc;

namespace COMP003B.Assignment5.Controllers

{
    [ApiController]
    [Route("api/[controller]")]

    public class MusicController : Controller
    {
        [HttpGet]
        public ActionResult<List<Music>> GetMusic()
        {
            return Ok(MusicStore.Music);
        }

        [HttpGet("{id}")]

        public ActionResult<Music> GetMusic(int id)
        {
            var music = MusicStore.Music.FirstOrDefault(p => p.Id == id);

            if (music is null)
                return NotFound();

            return Ok(music);
        }

        [HttpPost]

        public ActionResult<Music> CreateMusic(Music music)
        {
            music.Id = MusicStore.Music.Max(p => p.Id) + 1;

            MusicStore.Music.Add(music);

            return CreatedAtAction(nameof(GetMusic), new { id = music.Id });
        }

        [HttpPut("{id}")]

        public IActionResult UpdateMusic(int id, Music updatedMusic)
        {
            var existingMusic = MusicStore.Music.FirstOrDefault(p => p.Id == id);

            if (existingMusic is null)
                return NotFound();

            existingMusic.Name = updatedMusic.Name;
            existingMusic.Price = updatedMusic.Price;

            return NoContent();
        }

        [HttpDelete("{id}")]

        public IActionResult DeleteMusic(int id)
        {
            var music = MusicStore.Music.First(p => p.Id == id);
            if (music is null)
                return NotFound();

            MusicStore.Music.Remove(music);

            return NoContent();
        }

        [HttpGet("filter")]

        public ActionResult<List<Music>> FilterMusic(decimal price)
        {
            var filteredMusic = MusicStore.Music
                .Where(p => p.Price <= price)
                .OrderBy(p => p.Price)
                .ToList();

            return Ok(filteredMusic);
        }

        [HttpGet("names")]

        public ActionResult<List<string>> GetMusicNames()
        {
            var musicNames = MusicStore.Music
                .OrderBy(p => p.Name)
                .Select(p => p.Name)
                .ToList();

            return Ok(musicNames);
        }
    }
}
