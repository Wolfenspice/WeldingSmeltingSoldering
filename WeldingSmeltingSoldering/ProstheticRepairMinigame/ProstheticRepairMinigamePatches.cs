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

using CUCoreLib.Helpers;
using HarmonyLib;
using System.Linq;
using Wolfenspice.WeldingSmeltingSoldering.Items;

namespace Wolfenspice.WeldingSmeltingSoldering.ProstheticRepairMinigame {
    /// <summary>
    /// Utilities and patches to replace the original prosthetic repair minigame.
    /// </summary>
    public static class ProstheticRepairMinigamePatches {

        /// <summary>
        /// Patches <see cref="Item.TryProsthesisRepair"/> and replaces the minigame with <see cref="ProstheticRepairMinigameOverride"/>.
        /// </summary>
        [HarmonyPatch(typeof(Item), nameof(Item.TryProsthesisRepair))]
        public static class TryProsthesisRepairPatch {

            /// <summary>
            /// Tries to get a tool with the welding quality from the indicated slot.
            /// </summary>
            /// <param name="slot">Slot to inspect.</param>
            /// <returns>The item with welding quality or null if there was no such item.</returns>
            private static Item? GetHeldWelder(InventorySlot slot) {
                Item? welder = null;
                if (slot.transform.childCount > 0) {
                    Item held = slot.transform.GetChild(0).GetComponent<Item>();
                    if (held.Stats.qualities.Any(qual => qual.id == Qualities.Welding)) {
                        welder = held;
                    }
                }
                return welder;
            }

            /// <summary>
            /// Ordered collection of predicates used to determine specific item
            /// slots by priority.
            /// </summary>
            private static readonly System.Func<InventorySlot, bool>[] slotChecks = [
                slot => slot.isMainHand, // Main hand slot.
                slot => slot.isHand && !slot.isMainHand, // Alternate hand slot.
                slot => slot.limb.isHead // Mouth slot.
            ];

            /// <summary>
            /// Determines if the indicated welding tool has a battery with charge.
            /// </summary>
            /// <param name="welder">Item to inspect.</param>
            /// <returns>True if the tool has a battery with charge, false otherwise.</returns>
            private static bool WeldingToolHasCharge(Item? welder) {
                return welder != null && welder.battery != null && welder.battery.hasBattery && welder.battery.hasCharge;
            }

            /// <summary>
            /// Gets the best candidate welding tool to use for the welding minigame.
            /// Prefers the tool in the main hand, then the alternate hand, then the mouth,
            /// then the welding tool with the highest condition.
            /// </summary>
            /// <param name="body">Player body for which to search for welding tools.</param>
            /// <returns>The welding tool item to use for the minigame or null if no tool was found.</returns>
            private static Item? GetBestWeldingTool(Body body) {
                Item? bestWelder = null;
                foreach (var slotPredicate in slotChecks) {
                    InventorySlot? slot = body.slots.FirstOrDefault(slotPredicate);
                    if (slot != null) {
                        bestWelder = GetHeldWelder(slot);
                        if (WeldingToolHasCharge(bestWelder)) {
                            break;
                        }
                    }
                }
                if (bestWelder == null) {
                    var weldingItems = body.GetAllItemsThorough().Where(item => item.Stats.qualities.Any(qual => qual.id == Qualities.Welding)).ToList();
                    if (weldingItems.Any()) {
                        bestWelder = weldingItems.Aggregate((max, current) => current.condition > max.condition ? current : max);
                    }
                }
                return bestWelder;
            }

#pragma warning disable IDE0060 //Function signatures must include parameters for patching even if they are unused
            /// <summary>
            /// Patches <see cref="Item.TryProsthesisRepair"/>.
            /// </summary>
            /// <param name="item">The repair material item used for the minigame.</param>
            /// <param name="limb">The limb on which the repair is being made.</param>
            /// <param name="holeCount">The number of holes to place.</param>
            /// <param name="prosthesisType">The type of the prosthetic.</param>
            /// <returns>
            /// True if the base game or otherwise patched <see cref="Item.TryProsthesisRepair(Item, Limb, int, string)"/>
            /// should run, false otherwise.
            /// </returns>
            [HarmonyPrefix]
            [HarmonyBefore(DependencyConstants.HerobrineProsthetics)]
            private static bool Prefix(Item item, Limb limb, int holeCount, string prosthesisType) {
                string itemID = limb.prostheticInfo.itemId.ToLower();
                if (
                    !limb.prostheticInfo.hasProsthetic ||
                    limb.dislocated ||
                    limb.muscleHealth >= 99f ||
                    limb.prostheticInfo.itemId != prosthesisType ||
                    itemID == "peglimb" || // Base game wooden prosthetic
                    itemID == "prosthetic_arm_wood" || // Herobrine Prosthetics wooden arm
                    itemID == "prosthetic_leg_wood" // Herobrine Prosthetics wooden leg
                ) {
                    // If the limb is wooden or need not be repaired, do not override the minigame.
                    return true;
                }
                var body = PlayerCamera.main.body;
                if (body.skills.INT < 12) {
                    limb.body.talker.Talk(ProstheticRepairConstants.CannotUseWelder);
                    return false;
                }
                Item? bestWelder = GetBestWeldingTool(body);
                if (bestWelder != null) {
                    if (bestWelder.condition < 0.01f) {
                        if (bestWelder.battery.hasBattery) {
                            limb.body.talker.Talk(ProstheticRepairConstants.WelderBatteryIsDead);
                        }
                        else {
                            limb.body.talker.Talk(ProstheticRepairConstants.WelderNoBattery);
                        }
                    }
                    // If the Herobrine Prosthetics mod is present, use the custom minigames provided
                    // by that mod instead.
                    else if (Harmony.HasAnyPatches(DependencyConstants.HerobrineProsthetics)) {
                        return true;
                    }
                    else {
                        CUCoreMinigames.TryStartDefinition(() => new ProstheticRepairMinigameOverride(item, bestWelder, limb), item);
                    }

                }
                else {
                    PlayerCamera.main.ToggleWoundView(true);
                    body.talker.Talk(ProstheticRepairConstants.NeedAWelder);
                }
                return false;
            }
#pragma warning restore
        }
    }
}
