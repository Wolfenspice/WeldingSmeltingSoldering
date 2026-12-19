using UnityEngine;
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

namespace Wolfenspice.WeldingSmeltingSoldering.Items.Components {
    /// <summary>
    /// A custom behavior component to prevent an object from being held. Similar to the
    /// logic for the campfire object.
    /// </summary>
    public sealed class PreventHoldingComponent : MonoBehaviour {

        /// <summary>
        /// The furnace item for this component.
        /// </summary>
        private Item? item = null;

        /// <summary>
        /// Called when the object is instantiated.
        /// </summary>
        public void Awake() {
            item = GetComponent<Item>();
        }

        /// <summary>
        /// Main update loop.
        /// </summary>
        public void Update() {
            if (item == null) {
                return;
            }
            var body = PlayerCamera.main.body;
            //Get the slot of the item, then drop it if it is held
            int slotIndex = System.Array.FindIndex(body.slots, slot => slot.transform.childCount > 0 && slot.transform.GetChild(0).GetComponent<Item>() == item);
            if (slotIndex != -1) {
                body.DropItem(slotIndex);
            }
            item.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
        }
    }
}
