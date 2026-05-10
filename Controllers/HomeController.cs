using Microsoft.AspNetCore.Mvc;
using MYGame.Data;
using MYGame.Models;

namespace MYGame.Controllers
{
    public class HomeController : Controller
    {
        private readonly GameDbContext _context;

        public HomeController(GameDbContext context)
        {
            _context = context;
        }

        // =========================
        // START SCREEN
        // =========================
        public IActionResult Index()
        {
            var players = _context.Players.ToList();
            return View(players);
        }

        // =========================
        // CREATE NEW PLAYER
        // =========================
        [HttpPost]
        public IActionResult CreatePlayer(string name)
        {
            var player = new Player
            {
                Name = name,
                Level = 1,
                XP = 0,
                Gold = 100,
                HP = 100,
                MaxHP = 100,
                Mana = 50,
                MaxMana = 50,
                Strength = 10,
                Defense = 10,
                Agility = 10,
                IsAlive = true
            };

            _context.Players.Add(player);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // =========================
        // ENTER GAME WORLD
        // =========================
        public IActionResult Game(int playerId)
        {
            var player = _context.Players
                .FirstOrDefault(x => x.PlayerID == playerId);

            if (player == null)
                return RedirectToAction("Index");

            return View(player);
        }
    }
}