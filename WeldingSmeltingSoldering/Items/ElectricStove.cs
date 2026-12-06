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
    /// Defines the electric stove item.
    /// </summary>
    public static class ElectricStove {

        /// <summary>
        /// Unique string ID for the item.
        /// </summary>
        public const string StringID = "electricstove";

        /// <summary>
        /// Standard name for the item.
        /// </summary>
        private const string Name = "Electric Stove";

        /// <summary>
        /// Standard description for the item.
        /// </summary>
        private const string Description = "A portable electric stove.";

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
            var icon = AssetLoader.LoadEmbeddedSprite("electricstove.png");

            ItemRegistry.Register(
                StringID,
                new CustomItemInfo {
                    category = "custom",
                    fullName = LocalizedName,
                    description = LocalizedDescription,
                    Icon = icon,
                    usable = false,
                    usableWithLMB = false,
                    destroyAtZeroCondition = false,
                    weight = 0.1f,
                    rec = new Recognition(10),
                    qualities = [
                        new(Qualities.HeatSource, 30f)
                    ],
                    tags = "cangetwet",
                    value = 20,
                    Battery = new BatteryProperties {
                        Preset = BatteryItem.BatteryPreset.Small
                    },
                    slotRotation = 270.0f,
                    DropPool = DropPool.AllTraders | DropPool.Corpse | DropPool.ContainerCrate | DropPool.CapsuleContainer,
                    WorldSpawnPerChunk = 0.02f
                }
            );

            RecipeRegistry.Register(new Recipe {
                INT = 11,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = StringID, amount = 1 },
                items = [
                    new RecipeItem(0.0f){ specificId = "scraptube", destroyItem = true },
                    new RecipeItem(0.0f){ specificId = "plasticchunk", destroyItem = true },
                    new RecipeItem(0.9f){ specificId = "circuitboard", destroyItem = true },
                    new RecipeItem(0.0f){ specificId = "bundleofwires", destroyItem = true },
                    new RecipeItem(0.9f){ specificId = "smallbattery", destroyItem = true },
                    new RecipeItem(0.0f){ quality = Qualities.Hammering, destroyItem = false },
                    new RecipeItem(0.0f){ quality = Qualities.Soldering, destroyItem = false },
                    new RecipeItem(0.0f){ quality = Qualities.HeatSource, destroyItem = false },
                ]
            });
        }
    }
}
