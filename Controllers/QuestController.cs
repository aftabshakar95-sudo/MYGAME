using Microsoft.AspNetCore.Mvc;
using MYGame.Data;
using MYGame.Models;

namespace MYGame.Controllers
{
    public class QuestController : Controller
    {
        private readonly GameDbContext _context;

        public QuestController(GameDbContext context)
        {
            _context = context;
        }

        // =========================
        // QUEST LIST
        // =========================
        public IActionResult Index(int playerId)
        {
            var quests = _context.Quests.ToList();

            var playerQuests =
                _context.PlayerQuests
                .Where(x => x.PlayerID == playerId)
                .ToList();

            ViewBag.Player =
                _context.Players.Find(playerId);

            ViewBag.PlayerQuests = playerQuests;

            return View(quests);
        }

        // =========================
        // ACCEPT QUEST
        // =========================
        [HttpPost]
        public IActionResult Accept(int playerId, int questId)
        {
            var exists =
                _context.PlayerQuests
                .FirstOrDefault(x =>
                    x.PlayerID == playerId &&
                    x.QuestID == questId);

            if (exists == null)
            {
                var pq = new PlayerQuest
                {
                    PlayerID = playerId,
                    QuestID = questId,
                    Kills = 0,
                    IsCompleted = false
                };

                _context.PlayerQuests.Add(pq);
                _context.SaveChanges();
            }

            return RedirectToAction("Index",
                new { playerId });
        }

        // =========================
        // UPDATE KILL (CALLED FROM COMBAT)
        // =========================
        public void AddKill(int playerId, string enemyName)
        {
            var playerQuests =
                _context.PlayerQuests
                .Where(x =>
                    x.PlayerID == playerId &&
                    !x.IsCompleted)
                .ToList();

            foreach (var pq in playerQuests)
            {
                var quest =
                    _context.Quests.Find(pq.QuestID);

                if (quest != null &&
                    quest.TargetEnemy == enemyName)
                {
                    pq.Kills++;

                    if (pq.Kills >= quest.RequiredKills)
                    {
                        pq.IsCompleted = true;

                        var player =
                            _context.Players.Find(playerId);

                        if (player != null)
                        {
                            player.XP += quest.RewardXP;
                            player.Gold += quest.RewardGold;
                        }
                    }
                }
            }

            _context.SaveChanges();
        }
    }
}