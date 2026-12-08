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
using UnityEngine;
using Wolfenspice.WeldingSmeltingSoldering.Locale;

namespace Wolfenspice.WeldingSmeltingSoldering.Items {
    /// <summary>
    /// Defines the furnace pack item.
    /// </summary>
    public static class FurnacePack {
        /// <summary>
        /// Unique string ID for the item.
        /// </summary>
        public const string StringID = "furnacepack";

        /// <summary>
        /// Standard name for the item.
        /// </summary>
        private const string Name = "Portable Furnace";

        /// <summary>
        /// Standard description for the item.
        /// </summary>
        private const string Description = "A portable furnace. Generates heat.";

        /// <summary>
        /// Localized name for the item.
        /// </summary>
        private static string LocalizedName => LocaleRegistry.Get(LocaleConstants.Item, StringID, Name);

        /// <summary>
        /// Localized description for the item.
        /// </summary>
        private static string LocalizedDescription => LocaleRegistry.Get(LocaleConstants.Item, StringID + LocaleConstants.Dsc, Description);

        /// <summary>
        /// Frames for the animated furnace pack.
        /// </summary>
        private static readonly Sprite[] furnacePackFrames = SpriteAnimator.LoadFrames("furnacepack", 16);

        /// <summary>
        /// Registers new items with the <see cref="ItemRegistry"/> and recipes with the <see cref="RecipeRegistry"/>.
        /// </summary>
        public static void Register() {
            var icon = AssetLoader.LoadEmbeddedSprite("furnacepack.frame_015.png");

            ItemRegistry.Register(
                StringID,
                new CustomItemInfo {
                    category = "custom",
                    fullName = LocalizedName,
                    description = LocalizedDescription,
                    decayMinutes = 90f,
                    Icon = icon,
                    usable = false,
                    usableWithLMB = false,
                    destroyAtZeroCondition = false,
                    weight = 5f,
                    rec = new Recognition(10),
                    qualities = [
                        new(Qualities.HeatSource, 50f),
                        new(Qualities.Forge, 50f)
                    ],
                    tags = "backflip,cangetwet",
                    value = 40,
                    untradeable = false,
                    wearable = true,
                    desiredWearLimb = "UpTorso",
                    wearSlotId = "back",
                    wearableIsolation = 0.1f,
                    wearableVisualOffset = 5,
                    WornSprite = icon,
                    Battery = new BatteryProperties {
                        Preset = BatteryItem.BatteryPreset.Medium
                    },
                    CustomData =
                    {
                        ["warmth"] = 0.05f,
                        ["warmthRange"] = 4.0f,
                        ["lightSize"] = 0.5f,
                        ["audioVolume"] = 0.2f,
                        ["frames"] = furnacePackFrames,
                        ["framesPerSecond"] = 3.0f
                    },
                    DropPool = DropPool.AllTraders | DropPool.Corpse | DropPool.ContainerCrate,
                    WorldSpawnPerChunk = 0.02f
                }
                .AddSpawnComponent<WarmthComponent>()
                .AddSpawnComponent<FireComponent>()
                .AddSpawnComponent<SpriteAnimatorComponent>()
            );

            RecipeRegistry.Register(new Recipe {
                INT = 12,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = StringID, amount = 1 },
                items = [
                    new(0.0f){ specificId = "scrappanel" },
                    new(0.0f){ specificId = "scrappanel" },
                    new(0.0f){ specificId = "scrappanel" },
                    new(0.9f){ specificId = "circuitboard" },
                    new(0.0f){ specificId = "bundleofwires" },
                    new(0.9f){ specificId = "mediumbattery" },
                    new(0.0f){ quality = new CraftingQuality(Qualities.Welding, 3), destroyItem = false},
                    new(0.0f){ quality = Qualities.Rippable},
                ]
            });
        }
    }
}
