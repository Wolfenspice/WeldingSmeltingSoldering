// Copyright(C) 2026
// 
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <https://www.gnu.org/licenses/>.

using CUCoreLib.Data;
using CUCoreLib.Helpers;
using CUCoreLib.Registries;
using HarmonyLib;
using UnityEngine;
using Wolfenspice.WeldingSmeltingSoldering.Locale;

namespace Wolfenspice.WeldingSmeltingSoldering.Items {
    /// <summary>
    /// Provides registration and world-generation behavior for raw clay items.
    /// </summary>
    public static class Clay {
        /// <summary>
        /// Unique string ID for the item.
        /// </summary>
        public const string StringID = "rawclay";

        /// <summary>
        /// Standard name for the item.
        /// </summary>
        private const string Name = "Raw Clay";

        /// <summary>
        /// Standard description for the item.
        /// </summary>
        private const string Description = "A chunk of raw clay.";

        /// <summary>
        /// Localized name for the item.
        /// </summary>
        private static string LocalizedName => LocaleRegistry.Get(LocaleConstants.Item, StringID, Name);

        /// <summary>
        /// Localized description for the item.
        /// </summary>
        private static string LocalizedDescription => LocaleRegistry.Get(LocaleConstants.Item, StringID + LocaleConstants.Dsc, Description);

        /// <summary>
        /// Drop chance when breaking a clay block.
        /// </summary>
        private const float DropChance = 0.2f;

        /// <summary>
        /// The ID of the clay block type from the base game.
        /// </summary>
        private const int ClayBlockId = 15;

        /// <summary>
        /// Registers new items with the <see cref="ItemRegistry"/>.
        /// </summary>
        public static void Register() {
            ItemRegistry.Register(StringID, new CustomItemInfo {
                category = "trash",
                fullName = LocalizedName,
                description = LocalizedDescription,
                weight = 0.2f,
                combineable = true,
                value = 1,
                rec = new Recognition(1),
                Icon = AssetLoader.LoadEmbeddedSprite("clay.png"),
            });
        }

#pragma warning disable IDE0060 //Function signatures must include parameters for patching even if they are unused
        /// <summary>
        /// Patches <see cref="WorldGeneration.DamageBlock"/> to enable obtaining raw clay from destroying clay blocks.
        /// </summary>
        [HarmonyPatch(typeof(WorldGeneration), nameof(WorldGeneration.DamageBlock), typeof(Vector2Int), typeof(float), typeof(bool), typeof(bool), typeof(bool))]
        public static class ClayDrop {

            /// <summary>
            /// Patches <see cref="WorldGeneration.DamageBlock"/>.
            /// </summary>
            /// <param name="__instance">The original <see cref="WorldGeneration"/> instance.</param>
            /// <param name="pos">The position of the damaged block.</param>
            /// <param name="dmg">The damage amount done to the block.</param>
            /// <param name="hitSound">True to play a hit sound, false otherwise.</param>
            /// <param name="bonusMetal">True if a bonus to damage should be applied if this block is metal, false otherwise.</param>
            /// <param name="ignoreLoot">True if loot drops should be disabled, false otherwise.</param>
            [HarmonyPrefix]
            private static void Prefix(WorldGeneration __instance, Vector2Int pos, float dmg, bool hitSound, bool bonusMetal, bool ignoreLoot) {
                if (__instance == null) return;
                ushort blockID = __instance.GetBlock(pos);
                if (blockID == ClayBlockId) {
                    BlockInfo? blockInfo = __instance.GetBlockInfo(blockID);
                    if (blockInfo == null) {
                        return;
                    }
                    // The block damage will be null if no damage has yet been done to this block.
                    BlockDamage? blockDamage = __instance.GetBlockDamage(pos);
                    float currentDamage = blockDamage != null ? blockDamage.damage : 0.0f;
                    // If this hit is about to destroy the block, potentially spawn raw clay from the block.
                    // Note that this generally can't be implemented with a Postfix because the block GameObject will
                    // already be destroyed. There is a potential for peculiar behavior here.
                    if (currentDamage + dmg >= blockInfo.health && Random.value <= DropChance) {
                        var createResult = Utils.Create("rawclay", __instance.BlockToWorldPos(pos), Random.value * 360.0f);
                        Logger.LogInfo($"Spawned clay at {__instance.BlockToWorldPos(pos)}.");
                        if (createResult == null) {
                            Logger.LogWarning("Could not spawn clay chunk after breaking clay block.");
                        }
                        else {
                            createResult.gameObject.GetComponent<Item>().condition = Random.Range(0.1f, 0.5f);
                        }
                    }
                }
            }
        }
#pragma warning restore
    }
}
