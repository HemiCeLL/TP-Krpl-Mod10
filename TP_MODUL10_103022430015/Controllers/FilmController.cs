using Microsoft.AspNetCore.Mvc;
using TP_MODUL10_103022430015.Models;

namespace TP_MODUL10_103022430015.Controllers
{
    [ApiController]
    [Route("api/Film")]
    public class FilmController : ControllerBase
    {
        private static List<Film> daftarFilm = new List<Film>
        {
            new Film { Judul = "Scott Pilgrim vs The World", Sutradara = "Edgar Wright", Tahun = "2010", Genre = "Comedy", Rating = "10.0" },
            new Film { Judul = "Grand Budapest Hotel", Sutradara = "Wes Anderson", Tahun = "2010", Genre = "Comedy", Rating = "9.5" },
            new Film { Judul = "The Dark Knight Rises", Sutradara = "Christopher Nolan", Tahun = "2012", Genre = "Action", Rating = "9.0" }
        };

        [HttpGet]
        public IActionResult AmbilSemuaFilm()
        {
            return Ok(daftarFilm);
        }

        [HttpGet("{index}")]
        public IActionResult AmbilFilmByIndex(int index)
        {
            bool indexTidakValid = index < 1 || index > daftarFilm.Count;
            if (indexTidakValid) return NotFound();

            return Ok(daftarFilm[index - 1]);
        }

        [HttpPost]
        public IActionResult TambahFilm([FromBody] Film filmBaru)
        {
            daftarFilm.Add(filmBaru);
            return Ok();
        }

        [HttpDelete("{index}")]
        public IActionResult HapusFilm(int index)
        {
            bool indexTidakValid = index < 1 || index > daftarFilm.Count;
            if (indexTidakValid) return NotFound();

            daftarFilm.RemoveAt(index - 1);
            return Ok();
        }
    }
}