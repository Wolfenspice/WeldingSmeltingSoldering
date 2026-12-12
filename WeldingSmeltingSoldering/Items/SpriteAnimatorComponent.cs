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
using UnityEngine;

namespace Wolfenspice.WeldingSmeltingSoldering.Items {
    public class SpriteAnimatorComponent : MonoBehaviour {

        /// <summary>
        /// The furnace item for this component.
        /// </summary>
        private Item? item = null;

        /// <summary>
        /// Used to animate the sprite.
        /// </summary>
        private SpriteAnimator? effectAnimator;

        /// <summary>
        /// The sprite renderer for the item.
        /// </summary>
        private SpriteRenderer? renderer;

        /// <summary>
        /// Indicates if the effect requires a battery to play.
        /// </summary>
        private bool requiresBattery;

        /// <summary>
        /// Indicates if the item uses a battery.
        /// </summary>
        private bool itemUsesBattery;

        /// <summary>
        /// Called when the object is instantiated.
        /// </summary>
        public void Awake() {
            item = GetComponent<Item>();
            renderer = GetComponent<SpriteRenderer>();
            effectAnimator = new(
                ItemRegistry.GetCustomData<Sprite[]>(item, "frames", []),
                ItemRegistry.GetCustomData(item, "framesPerSecond", 1.0f),
                ItemRegistry.GetCustomData(item, "resetFrame", 0)
            );
            requiresBattery = ItemRegistry.GetCustomData(item, "requiresBattery", false);
            if (requiresBattery) {
                itemUsesBattery = item.UsesBattery();
            }
        }

        /// <summary>
        /// Main update loop.
        /// </summary>
        public void Update() {
            if (item == null || effectAnimator == null) {
                return;
            }
            if (requiresBattery && itemUsesBattery && !item.HasChargedBattery()) {
                Sprite resetframe = effectAnimator.Reset();
                renderer?.sprite = resetframe;
                return;
            }
            Sprite? frame = effectAnimator?.GetFrame(Time.deltaTime);
            if (frame != null) {
                renderer?.sprite = frame;
            }
        }

    }
}
