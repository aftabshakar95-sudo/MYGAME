using Microsoft.AspNetCore.Mvc;
using MYGame.Data;
using MYGame.Models;
using System.Linq;
using System.Collections.Generic;

namespace MYGame.Controllers
{
    public class ShopController : Controller
    {
        private readonly GameDbContext _context;

        public ShopController(GameDbContext context)
        {
            _context = context;
        }

        // =========================
        // SHOP SCREEN
        // =========================
        public IActionResult Index(int playerId)
        {
            var items = _context.Items.ToList(); // ONLY THIS

            ViewBag.PlayerId = playerId;

            return View(items);
        }

        // =========================
        // BUY ITEM
        // =========================
        [HttpPost]
        public IActionResult Buy(int playerId, int itemId)
        {
            var player =
                _context.Players.Find(playerId);

            var item =
                _context.Items.Find(itemId);

            if (player == null || item == null)
            {
                return RedirectToAction("Index",
                    new { playerId });
            }

            // =========================
            // NOT ENOUGH GOLD
            // =========================
            if (player.Gold < item.Price)
            {
                TempData["Error"] =
                    "Not enough gold!";

                return RedirectToAction("Index",
                    new { playerId });
            }

            // =========================
            // REMOVE GOLD
            // =========================
            player.Gold -= item.Price;

            // =========================
            // CHECK INVENTORY
            // =========================
            var inventoryItem =
                _context.PlayerInventory
                .FirstOrDefault(x =>
                    x.PlayerID == playerId &&
                    x.ItemID == itemId);

            if (inventoryItem != null)
            {
                inventoryItem.Quantity++;
            }
            else
            {
                inventoryItem =
                    new PlayerInventory
                    {
                        PlayerID = playerId,
                        ItemID = itemId,
                        Quantity = 1
                    };

                _context.PlayerInventory.Add(
                    inventoryItem);
            }

            // =========================
            // SAVE TRANSACTION
            // =========================
            var transaction =
                new Transaction
                {
                    PlayerID = playerId,
                    Amount = item.Price,
                    Type = "Spend",
                    Reason = $"Bought {item.Name}"
                };

            _context.Transactions.Add(transaction);

            _context.SaveChanges();

            TempData["Success"] =
                $"Bought {item.Name}!";

            return RedirectToAction("Index",
                new { playerId });
        }

        // =========================
        // SELL ITEM
        // =========================
        [HttpPost]
        public IActionResult Sell(int playerId, int itemId)
        {
            var player =
                _context.Players.Find(playerId);

            var item =
                _context.Items.Find(itemId);

            var inventoryItem =
                _context.PlayerInventory
                .FirstOrDefault(x =>
                    x.PlayerID == playerId &&
                    x.ItemID == itemId);

            if (player == null ||
                item == null ||
                inventoryItem == null)
            {
                return RedirectToAction("Index",
                    new { playerId });
            }

            // =========================
            // GIVE GOLD
            // =========================
            int sellPrice = item.Price / 2;

            player.Gold += sellPrice;

            // =========================
            // REMOVE ITEM
            // =========================
            inventoryItem.Quantity--;

            if (inventoryItem.Quantity <= 0)
            {
                _context.PlayerInventory.Remove(
                    inventoryItem);
            }

            // =========================
            // SAVE TRANSACTION
            // =========================
            var transaction =
                new Transaction
                {
                    PlayerID = playerId,
                    Amount = sellPrice,
                    Type = "Earn",
                    Reason = $"Sold {item.Name}"
                };

            _context.Transactions.Add(transaction);

            _context.SaveChanges();

            TempData["Success"] =
                $"Sold {item.Name}!";

            return RedirectToAction("Index",
                new { playerId });
        }
    }
}