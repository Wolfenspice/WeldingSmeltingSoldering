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
                string batterySpawnType = "";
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
    }
}
