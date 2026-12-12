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

using BepInEx;

namespace Wolfenspice.WeldingSmeltingSoldering.Items {
    /// <summary>
    /// Utilities for items and item attributes.
    /// </summary>
    public static class ItemExtensions {

        /// <summary>
        /// Determines if an item uses a battery.
        /// </summary>
        /// <param name="item">Item to inspect.</param>
        /// <returns>True if the item uses a battery, false otherwise.</returns>
        public static bool UsesBattery(this Item? item) {
            return item != null && item.battery != null && !item.battery.batteryType.IsNullOrWhiteSpace();
        }

        /// <summary>
        /// Determines if an item has a charged battery.
        /// </summary>
        /// <param name="item">Item to inspect.</param>
        /// <returns>True if the item has a charged battery, false otherwise.</returns>
        public static bool HasChargedBattery(this Item? item) {
            return item != null && item.battery != null && item.battery.hasBattery && item.battery.hasCharge;
        }
    }
}
