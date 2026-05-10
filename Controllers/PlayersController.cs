using Microsoft.AspNetCore.Mvc;
using MYGame.Data;
using MYGame.Models;

namespace MYGame.Controllers
{
    public class PlayersController : Controller
    {
        private readonly GameDbContext _context;

        public PlayersController(GameDbContext context)
        {
            _context = context;
        }

        // =========================
        // LIST PLAYERS
        // =========================
        public IActionResult Index()
        {
            var players = _context.Players.ToList();
            return View(players);
        }

        // =========================
        // CREATE (GET)
        // =========================
        public IActionResult Create()
        {
            return View();
        }

        // =========================
        // CREATE (POST)
        // =========================
        [HttpPost]
        public IActionResult Create(Player player)
        {
            if (ModelState.IsValid)
            {
                // Default starting values (RPG logic)
                player.Level = 1;
                player.XP = 0;
                player.Gold = 100;
                player.HP = 100;
                player.Mana = 50;
                player.Strength = 10;
                player.Defense = 10;
                player.Agility = 10;

                _context.Players.Add(player);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(player);
        }
        public void RecalculateStats(Player player)
        {
            var weapon = _context.Items
                .FirstOrDefault(x => x.ItemID == player.EquippedWeaponID);

            var armor = _context.Items
                .FirstOrDefault(x => x.ItemID == player.EquippedArmorID);

            player.Strength = 10;
            player.Defense = 10;

            if (weapon != null)
                player.Strength += weapon.Damage;

            if (armor != null)
                player.Defense += armor.Defense;
        }
    }
}