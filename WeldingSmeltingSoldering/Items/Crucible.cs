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

namespace Wolfenspice.WeldingSmeltingSoldering.Items {
    /// <summary>
    /// Defines the crucible item.
    /// </summary>
    public static class Crucible {
        /// <summary>
        /// Unique string ID for the item.
        /// </summary>
        public const string StringID = "crucible";

        /// <summary>
        /// Standard name for the item.
        /// </summary>
        private const string Name = "Crucible";

        /// <summary>
        /// Standard description for the item.
        /// </summary>
        private const string Description = "A small crucible for smelting. Repaired with thermite.";

        /// <summary>
        /// Registers new items with the <see cref="ItemRegistry"/>.
        /// </summary>
        public static void Register() {
            ItemRegistry.Register(StringID, new CustomItemInfo {
                category = "tool",
                fullName = Name,
                description = Description,
                weight = 0.2f,
                value = 15,
                rec = new Recognition(8),
                destroyAtZeroCondition = false,
                qualities = [
                    new(Qualities.HeatSource, 5f),
                    new(Qualities.Forge, 10f)
                ],
                slotRotation = 270.0f,
                DropPool = DropPool.AllTraders | DropPool.Corpse,
                WorldSpawnPerChunk = 0.01f,
                Icon = AssetLoader.LoadEmbeddedSprite("crucible.png"),
            });
            // Craft the crucible with bowl and nails
            RecipeRegistry.Register(new Recipe {
                INT = 10,
                category = Recipes.RecipeCategory.Tools,
                result = new RecipeResult { id = StringID, amount = 1, resultCondition = 0.0f },
                items = [
                    new(0.0f){specificId = "soup", destroyItem = true},
                    new(0.0f){quality = new(Qualities.Nails, 3), destroyItem = false},
                    new(0.0f){quality = new(Qualities.Hammering, 1), destroyItem = false},
                ]
            });
            // Repair it with thermite
            RecipeRegistry.Register(new Recipe {
                INT = 10,
                category = Recipes.RecipeCategory.Tools,
                result = new RecipeResult { id = StringID, amount = 1, resultCondition = 1.0f },
                isRepair = true,
                items = [
                    new(0.0f){specificId = StringID, noMaxCondition = false},
                    new(0.9f){specificId = ThermitePowder.StringID, destroyItem = true},
                ]
            });
            RecipeRegistry.Register(new Recipe {
                INT = 10,
                category = Recipes.RecipeCategory.Tools,
                result = new RecipeResult { id = StringID, amount = 1, resultCondition = 1.0f },
                isRepair = true,
                items = [
                    new(0.0f){specificId = StringID, noMaxCondition = false},
                    new(0.9f){specificId = VolatileThermitePowder.StringID, destroyItem = true},
                ]
            });
        }
    }
}
