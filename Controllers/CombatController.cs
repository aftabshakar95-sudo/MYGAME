using Microsoft.AspNetCore.Mvc;
using MYGame.Data;
using MYGame.Models;

namespace MYGame.Controllers
{
    public class CombatController : Controller
    {
        private readonly GameDbContext _context;

        private static Dictionary<int, int> turnCounter = new();

        public CombatController(GameDbContext context)
        {
            _context = context;
        }

        public IActionResult Arena(int playerId, int enemyId)
        {
            var player = _context.Players.FirstOrDefault(x => x.PlayerID == playerId);
            var enemy = _context.Enemies.FirstOrDefault(x => x.EnemyID == enemyId);

            if (player == null || enemy == null)
                return Content("Missing Data");

            // FORCE BALANCED STATS (IMPORTANT)
            player.MaxHP = 200;
            player.HP = player.MaxHP;

            enemy.MaxHP = 300;
            enemy.HP = enemy.MaxHP;

            player.IsAlive = true;
            enemy.IsAlive = true;

            ViewBag.Player = player;
            ViewBag.Enemy = enemy;

            return View();
        }

        // =========================
        // NORMAL ATTACK
        // =========================
        [HttpPost]
        public JsonResult Attack(int playerId, int enemyId)
        {
            var player = _context.Players.FirstOrDefault(x => x.PlayerID == playerId);
            var enemy = _context.Enemies.FirstOrDefault(x => x.EnemyID == enemyId);

            if (!turnCounter.ContainsKey(playerId))
                turnCounter[playerId] = 0;

            turnCounter[playerId]++;

            if (turnCounter[playerId] > 15)
            {
                return Json(new { success = false, message = "Battle ended by limit" });
            }

            int damage = System.Math.Max(5, player.Strength - enemy.Defense / 2);

            enemy.HP -= damage;
            enemy.HP = System.Math.Max(0, enemy.HP);

            if (enemy.HP <= 0)
            {
                enemy.IsAlive = false;
                player.XP += enemy.XPReward;
                player.Gold += enemy.GoldReward;

                LevelUp(player);
            }

            _context.SaveChanges();

            return Json(new
            {
                success = true,
                damage,
                enemyHP = enemy.HP,
                enemyMaxHP = enemy.MaxHP,
                enemyAlive = enemy.IsAlive,
                playerLevel = player.Level
            });
        }

        // =========================
        // SKILLS (MULTI ELEMENT SYSTEM)
        // =========================
        [HttpPost]
        public JsonResult SkillAttack(int playerId, int enemyId, string type)
        {
            var player = _context.Players.FirstOrDefault(x => x.PlayerID == playerId);
            var enemy = _context.Enemies.FirstOrDefault(x => x.EnemyID == enemyId);

            int baseDamage = player.Strength;

            int multiplier = type switch
            {
                "fire" => 2,
                "thunder" => 3,
                "storm" => 4,
                "lightning" => 5,
                _ => 1
            };

            int damage = baseDamage * multiplier;

            // IMPORTANT: prevent instant kill
            damage = System.Math.Min(damage, enemy.MaxHP / 4);

            enemy.HP -= damage;
            enemy.HP = System.Math.Max(0, enemy.HP);

            if (enemy.HP <= 0)
            {
                enemy.IsAlive = false;
                player.XP += enemy.XPReward;
                player.Gold += enemy.GoldReward;

                LevelUp(player);
            }

            _context.SaveChanges();

            return Json(new
            {
                success = true,
                type,
                damage,
                enemyHP = enemy.HP,
                enemyMaxHP = enemy.MaxHP,
                enemyAlive = enemy.IsAlive
            });
        }

        // =========================
        // ENEMY ALWAYS ATTACKS
        // =========================
        [HttpPost]
        public JsonResult EnemyAttack(int playerId, int enemyId)
        {
            var player = _context.Players.FirstOrDefault(x => x.PlayerID == playerId);
            var enemy = _context.Enemies.FirstOrDefault(x => x.EnemyID == enemyId);

            int damage = System.Math.Max(3, enemy.Attack - player.Defense / 2);

            player.HP -= damage;
            player.HP = System.Math.Max(0, player.HP);

            if (player.HP <= 0)
                player.IsAlive = false;

            _context.SaveChanges();

            return Json(new
            {
                success = true,
                damage,
                playerHP = player.HP,
                playerMaxHP = player.MaxHP,
                playerAlive = player.IsAlive
            });
        }

        // =========================
        // LEVEL SYSTEM
        // =========================
        private void LevelUp(Player player)
        {
            int req = player.Level * 100;

            if (player.XP >= req)
            {
                player.Level++;
                player.Strength += 5;
                player.Defense += 3;
                player.MaxHP += 30;
                player.HP = player.MaxHP;
            }
        }
    }
}