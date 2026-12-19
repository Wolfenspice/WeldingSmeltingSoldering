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

using CUCoreLib.Networking;
using CUCoreLib.Registries;
using UnityEngine;

namespace Wolfenspice.WeldingSmeltingSoldering.Items.Components {
    /// <summary>
    /// A component that allows an item to provide warmth while the player is near it.
    /// The item must have CustomData attributes "warmth" and "warmthRange" for this to take effect.
    /// </summary>
    public sealed class WarmthComponent : MonoBehaviour {
        /// <summary>
        /// The associated item to provide warmth.
        /// </summary>
        private Item? item;
        /// <summary>
        /// The warmth amount in degree increase per second.
        /// </summary>
        private float warmth;
        /// <summary>
        /// The squared range in units for which the warmth effect should be applied.
        /// </summary>
        private float warmthRange;

        /// <summary>
        /// Indicates if the effect requires a battery.
        /// </summary>
        private bool requiresBattery = false;

        /// <summary>
        /// Indicates if the item uses a battery.
        /// </summary>
        private bool itemUsesBattery = false;

        /// <summary>
        /// Called when the object is instantiated.
        /// </summary>
        public void Awake() {
            item = GetComponent<Item>();
            warmth = ItemRegistry.GetCustomData(item, "warmth", 0.0f);
            warmthRange = ItemRegistry.GetCustomData(item, "warmthRange", 0.0f);
            requiresBattery = ItemRegistry.GetCustomData(item, "requiresBattery", false);
            if (requiresBattery) {
                itemUsesBattery = item.UsesBattery();
            }
        }

        /// <summary>
        /// Called as part of the main update loop while the object is active.
        /// </summary>
        public void Update() {
            if (item == null || warmth == 0.0f || warmthRange == 0.0f) {
                return;
            }
            // If this item is battery-powered, only provide warmth if it has a battery and charge.
            if (requiresBattery && itemUsesBattery && !item.HasChargedBattery()) {
                return;
            }
            if (MultiplayerApi.TryGetLocalBody(out var body)) {
                // Apply warmth based on distance
                float distance = (transform.position - body.transform.position).sqrMagnitude;
                if (distance < warmthRange) {
                    body.temperature += Mathf.Lerp(0.0f, warmth, (warmthRange - distance) / warmthRange) * Time.deltaTime;
                }
            }
        }
    }
}
