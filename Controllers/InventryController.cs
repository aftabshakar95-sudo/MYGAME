using Microsoft.AspNetCore.Mvc;
using MYGame.Data;
using MYGame.Models;
using System.Linq;

namespace MYGame.Controllers
{
    public class InventoryController : Controller
    {
        private readonly GameDbContext _context;

        public InventoryController(GameDbContext context)
        {
            _context = context;
        }

        // =========================
        // INVENTORY SCREEN
        // =========================
        public IActionResult Index(int playerId)
        {
            var inventory =
                _context.PlayerInventory
                .Where(x => x.PlayerID == playerId)
                .ToList();

            var player = _context.Players.Find(playerId);
            ViewBag.Player = player;

            ViewBag.Items =
                _context.Items.ToList();

            // expose equipped ids to the view (avoid using ViewBag outside of methods)
            ViewBag.WeaponId = player?.EquippedWeaponID;
            ViewBag.ArmorId = player?.EquippedArmorID;

            return View(inventory);
        }

        // =========================
        // EQUIP ITEM
        // =========================
        [HttpPost]
        public IActionResult Equip(int playerId, int itemId)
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
            // WEAPON
            // =========================
            if (item.Type == "Weapon")
            {
                player.EquippedWeaponID = item.ItemID;
            }

            // =========================
            // ARMOR
            // =========================
            if (item.Type == "Armor")
            {
                player.EquippedArmorID = item.ItemID;
            }

            _context.SaveChanges();

            return RedirectToAction("Index",
                new { playerId });
        }
        [HttpPost]
        public IActionResult UseItem(int playerId, int itemId)
        {
            var player = _context.Players.Find(playerId);
            var item = _context.Items.Find(itemId);

            if (player == null || item == null)
                return RedirectToAction("Index", new { playerId });

            // Example: Potion heals HP
            if (item.Type == "Potion")
            {
                player.HP += item.Damage; // use Damage as heal value

                if (player.HP > player.MaxHP)
                    player.HP = player.MaxHP;
            }

            _context.SaveChanges();

            return RedirectToAction("Index", new { playerId });
        }
        [HttpPost]
        public IActionResult EquipItem(int playerId, int itemId)
        {
            var player = _context.Players.Find(playerId);
            var item = _context.Items.Find(itemId);

            if (player == null || item == null)
                return RedirectToAction("Index", new { playerId });

            // =========================
            // EQUIP WEAPON
            // =========================
            if (item.Type == "Weapon")
            {
                player.EquippedWeaponID = itemId;
            }

            // =========================
            // EQUIP ARMOR
            // =========================
            if (item.Type == "Armor")
            {
                player.EquippedArmorID = itemId;
            }

            // Recalculate stats
            RecalculateStats(player);

            _context.SaveChanges();

            return RedirectToAction("Index", new { playerId });
        }

        private void RecalculateStats(Player player)
        {
            // Defensive: avoid dereferencing a null player
            if (player == null)
                return;

            // Ensure equipped references point to existing items; unequip if missing.
            if (player.EquippedWeaponID.HasValue)
            {
                var weapon = _context.Items.Find(player.EquippedWeaponID.Value);
                if (weapon == null)
                    player.EquippedWeaponID = null;
            }

            if (player.EquippedArmorID.HasValue)
            {
                var armor = _context.Items.Find(player.EquippedArmorID.Value);
                if (armor == null)
                    player.EquippedArmorID = null;
            }

            // NOTE: Complete stat recalculation requires base/original stats to reset to.
            // Without those base values available in the shown context, avoid modifying other stats here.
        }

        [HttpPost]
        public IActionResult DropItem(int playerId, int itemId)
        {
            var player = _context.Players.Find(playerId);

            // If player not found, nothing to do - redirect back
            if (player == null)
                return RedirectToAction("Index", new { playerId });

            var inv = _context.PlayerInventory
                .FirstOrDefault(x =>
                    x.PlayerID == playerId &&
                    x.ItemID == itemId);

            if (inv != null)
            {
                inv.Quantity--;

                if (inv.Quantity <= 0)
                {
                    _context.PlayerInventory.Remove(inv);
                }
            }

            // If item was equipped → unequip it
            if (player.EquippedWeaponID == itemId)
                player.EquippedWeaponID = null;

            if (player.EquippedArmorID == itemId)
                player.EquippedArmorID = null;

            RecalculateStats(player);

            _context.SaveChanges();

            return RedirectToAction("Index", new { playerId });
        }
    }
}