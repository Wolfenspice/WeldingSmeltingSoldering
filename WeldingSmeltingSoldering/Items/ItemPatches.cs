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

using CUCoreLib.Registries;
using HarmonyLib;
using UnityEngine;

namespace Wolfenspice.WeldingSmeltingSoldering.Items {
    /// <summary>
    /// Patches for <see cref="Item"/>.
    /// </summary>
    public static class ItemPatches {
        /// <summary>
        /// Patches <see cref="Item.Start"/> to allow an item to spawn with a smaller battery
        /// than the maximum size of battery it can hold. The base game and CUCoreLib do not
        /// natively support this behavior.
        /// </summary>
        [HarmonyPatch(typeof(Item), nameof(Item.Start))]
        public static class ItemStartPatch {
            [HarmonyPostfix]
            [HarmonyAfter(DependencyConstants.CUCoreLib)]
            private static void Postfix(Item __instance) {
                Transform root = __instance.GetComponentInParent<Transform>();
                BatteryItem? batteryItem = root.GetComponentInChildren<BatteryItem>();
                string batterySpawnType;
                if (batteryItem == null || batteryItem.notSpawnWithBattery) {
                    return;
                }
                batterySpawnType = ItemRegistry.GetCustomData(__instance, "batterySpawnType", "");
                switch (batterySpawnType.ToLower()) {
                    case ("smallbattery"):
                        batteryItem.batteryType = "smallbattery";
                        batteryItem.maxCharge = 50f;
                        break;
                    case ("mediumbattery"):
                        batteryItem.batteryType = "mediumbattery";
                        batteryItem.maxCharge = 100f;
                        break;
                    case ("largebattery"):
                        batteryItem.batteryType = "largebattery";
                        batteryItem.maxCharge = 300f;
                        break;
                    default:
                        break;
                }
            }
        }

#pragma warning disable IDE0060 //Function signatures must include parameters for patching even if they are unused
        /// <summary>
        /// Patches <see cref="WorldGeneration.DamageBlock"/> to enable obtaining raw clay from destroying clay blocks.
        /// </summary>
        [HarmonyPatch(typeof(WorldGeneration), nameof(WorldGeneration.DamageBlock), typeof(Vector2Int), typeof(float), typeof(bool), typeof(bool), typeof(bool))]
        public static class DamageBlockPatch {

            private static void ClayDrop(WorldGeneration __instance, Vector2Int pos, float dmg) {
                BlockInfo? blockInfo = __instance.GetBlockInfo(Clay.BlockId);
                if (blockInfo == null) {
                    return;
                }
                // The block damage will be null if no damage has yet been done to this block.
                BlockDamage? blockDamage = __instance.GetBlockDamage(pos);
                float currentDamage = blockDamage != null ? blockDamage.damage : 0.0f;
                // If this hit is about to destroy the block, potentially spawn raw clay from the block.
                // Note that this generally can't be implemented with a Postfix because the block GameObject will
                // already be destroyed. There is a potential for peculiar behavior here.
                // Only drop clay from blocks that are likely within view.
                var blockPos = __instance.BlockToWorldPos(pos);
                if (currentDamage + dmg >= blockInfo.health && Random.value <= Clay.DropChance && MultiplayerUtilities.IsAnyPlayerWithin(blockPos, 50.0f)) {
                    var createResult = Utils.Create("rawclay", __instance.BlockToWorldPos(pos), Random.value * 360.0f);
                    Logger.LogInfo($"Spawned clay at {__instance.BlockToWorldPos(pos)}.");
                    createResult?.gameObject.GetComponent<Item>().condition = Random.Range(0.1f, 0.5f);
                }
            }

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
                if (blockID == Clay.BlockId) {
                    ClayDrop(__instance, pos, dmg);
                }
            }
        }
#pragma warning restore
    }
}
