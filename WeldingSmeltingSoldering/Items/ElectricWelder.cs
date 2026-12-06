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
using Wolfenspice.WeldingSmeltingSoldering.Locale;

namespace Wolfenspice.WeldingSmeltingSoldering.Items {
    /// <summary>
    /// Defines the electric welder item.
    /// </summary>
    public static class ElectricWelder {
        /// <summary>
        /// Unique string ID for the item.
        /// </summary>
        public const string StringID = "electricwelder";

        /// <summary>
        /// Standard name for the item.
        /// </summary>
        private const string Name = "Electric Welder";

        /// <summary>
        /// Standard description for the item.
        /// </summary>
        private const string Description = "A handheld electric welding tool.";

        /// <summary>
        /// Localized name for the item.
        /// </summary>
        private static string LocalizedName => LocaleRegistry.Get(LocaleConstants.Item, StringID, Name);

        /// <summary>
        /// Localized description for the item.
        /// </summary>
        private static string LocalizedDescription => LocaleRegistry.Get(LocaleConstants.Item, StringID + LocaleConstants.Dsc, Description);

        /// <summary>
        /// Registers new items with the <see cref="ItemRegistry"/> and recipes with the <see cref="RecipeRegistry"/>.
        /// </summary>
        public static void Register() {
            var icon = AssetLoader.LoadEmbeddedSprite("electricwelder.png");

            ItemRegistry.Register(
                StringID,
                new CustomItemInfo {
                    category = "tool",
                    fullName = LocalizedName,
                    description = LocalizedDescription,
                    Icon = icon,
                    usable = false,
                    usableWithLMB = false,
                    destroyAtZeroCondition = false,
                    weight = 1f,
                    rec = new Recognition(10),
                    qualities = [
                        new CraftingQuality(Qualities.Welding, 20f),
                    ],
                    tags = "cangetwet",
                    value = 20,
                    untradeable = false,
                    Battery = new BatteryProperties {
                        Preset = BatteryItem.BatteryPreset.Small
                    },
                    slotRotation = 270.0f,
                    DropPool = DropPool.AllTraders | DropPool.Corpse | DropPool.ContainerCrate | DropPool.CapsuleContainer,
                    WorldSpawnPerChunk = 0.02f,
                }
            );

            RecipeRegistry.Register(new Recipe {
                INT = 12,
                category = Recipes.RecipeCategory.Tools,
                result = new RecipeResult { id = StringID, amount = 1 },
                items = [
                    new RecipeItem(0.0f){ specificId = "scrappanel" },
                    new RecipeItem(0.0f){ specificId = "scrappanel" },
                    new RecipeItem(0.9f){ specificId = "circuitboard" },
                    new RecipeItem(0.0f){ specificId = "bundleofwires" },
                    new RecipeItem(0.9f){ specificId = "smallbattery" },
                    new RecipeItem(0.0f){ quality = Qualities.Soldering, destroyItem = false},
                    new RecipeItem(0.0f){ quality = Qualities.HeatSource, destroyItem = false},
                ]
            });
        }
    }
}
