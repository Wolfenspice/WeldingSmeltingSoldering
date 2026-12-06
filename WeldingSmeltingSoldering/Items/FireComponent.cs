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
using UnityEngine.Rendering.Universal;

namespace Wolfenspice.WeldingSmeltingSoldering.Items {
    internal class FireComponent : MonoBehaviour {
        /// <summary>
        /// The furnace item for this component.
        /// </summary>
        private Item? item = null;

        /// <summary>
        /// The sprite renderer for the item.
        /// </summary>
        private SpriteRenderer? renderer;

        /// <summary>
        /// The light component.
        /// </summary>
        private Light2D? light;

        /// <summary>
        /// The audio source component.
        /// </summary>
        private AudioSource? campfireLoop;

        /// <summary>
        /// The original game campfire prefab. Used to borrow audio and light settings.
        /// </summary>
        private static readonly GameObject? campfirePrefab = Resources.Load<GameObject>("campfire");

        /// <summary>
        /// Called when the object is instantiated.
        /// </summary>
        public void Awake() {
            item = GetComponent<Item>();
            renderer = GetComponent<SpriteRenderer>();
            var prefabLight = campfirePrefab?.gameObject.GetComponentInChildren<Light2D>();
            if (prefabLight != null) {
                light = ComponentUtils.Copy(prefabLight, gameObject, "transform", "gameObject");
                if (light != null) {
                    float lightSize = ItemRegistry.GetCustomData(item, "lightSize", 1.0f);
                    light.pointLightInnerRadius *= lightSize;
                    light.pointLightOuterRadius *= lightSize;
                }
            }
            else {
                Logger.LogError("Cannot load campfire light, potentially incorrect prefab type.");
            }
            var prefabAudio = campfirePrefab?.gameObject.GetComponentInChildren<AudioSource>();
            if (prefabAudio != null) {
                campfireLoop = ComponentUtils.Copy(
                    prefabAudio,
                    gameObject,
                    "minVolume",
                    "maxVolume",
                    "rolloffFactor",
                    "transform",
                    "gameObject",
                    "enabled",
                    "mute",
                    "playOnAwake"
                );
                if (campfireLoop != null) {
                    campfireLoop.mute = false;
                    campfireLoop.playOnAwake = false;
                    campfireLoop.volume *= ItemRegistry.GetCustomData(item, "audioVolume", 1.0f);
                }
            }
            else {
                Logger.LogError("Cannot load campfire audio, potentially incorrect prefab type.");
            }
        }

        /// <summary>
        /// Invoked after Awake and before Update.
        /// </summary>
        public void Start() {
            if (campfireLoop != null && !campfireLoop.isPlaying) {
                campfireLoop.enabled = true;
                campfireLoop.Play();
            }
        }

        /// <summary>
        /// Main update loop.
        /// </summary>
        public void Update() {
            if (item == null) {
                return;
            }
            if (item.isWet) {
                item.condition -= Time.deltaTime;
            }
            light?.intensity = 1f + Mathf.PerlinNoise1D(Time.time * 5f);
        }
    }
}
