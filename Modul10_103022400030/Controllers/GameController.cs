using Microsoft.AspNetCore.Mvc;
using Modul10_103022400030.Models;

namespace Modul10_103022400030.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameController : ControllerBase
    {
        public static List<Game> listGame = new List<Game>
        {
            new Game{Id = 1, Nama= "Valorant", Developer="Riot Games", TahunRilis= 2020,
                Genre= "FPS", Rating= 8.5, Platform= ["PC"],
                Mode= ["Multiplayer"], IsOnline= true, Harga= 0},
            new Game{Id = 2, Nama= "GTA V", Developer= "Rockstar Games", TahunRilis= 2013,
                Genre= "Open World", Rating= 9.5, Platform= ["PC", "PS4", "PS5", "Xbox"],
                Mode= ["Singleplayer", "Multiplayer"], IsOnline= true, Harga=300000 },
            new Game{Id = 3, Nama= "The Witcher 3", Developer= "CD Projekt Red", TahunRilis= 2015,
                Genre= "RPG", Rating= 9.7, Platform= ["PC", "PS4", "PS5", "Xbox", "Switch"],
                Mode=["Singleplayer"], IsOnline= false, Harga= 250000 }
        };

        [HttpGet]
        public ActionResult<List<Game>> Get()
        {
            return listGame;
        }

        [HttpGet("{i}")]
        public ActionResult<Game> GetByIndex(int i)
        {
            if (i < 0 || i >= listGame.Count)
                return NotFound();

            return listGame[i];
        }

        [HttpPost]
        public ActionResult<Game> AddGame([FromBody] Game game)
        {
            listGame.Add(game);
            return Ok(game);
        }

        [HttpDelete("{i}")]
        public ActionResult DeleteGame(int i)
        {
            if (i < 0 || i >= listGame.Count)
                return NotFound();

            listGame.RemoveAt(i);
            return Ok();
        }

        [HttpPut("{i}")]
        public ActionResult<Game> UpdateGame(int i, Game gameUpdate)
        {
            var index = listGame.FindIndex(g => g.Id == i);
            if (index == -1)
                return NotFound();

            listGame [index] = gameUpdate;
            return Ok(gameUpdate);

        }
        

    }
}
