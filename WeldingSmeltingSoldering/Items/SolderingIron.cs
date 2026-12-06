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
    /// Defines the soldering iron item.
    /// </summary>
    public static class SolderingIron {

        /// <summary>
        /// Unique string ID for the item.
        /// </summary>
        public const string StringID = "solderingiron";

        /// <summary>
        /// Standard name for the item.
        /// </summary>
        private const string Name = "Soldering Iron";

        /// <summary>
        /// Standard description for the item.
        /// </summary>
        private const string Description = "A primitive soldering iron made from copper.";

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
            var icon = AssetLoader.LoadEmbeddedSprite("solderingiron.png");

            ItemRegistry.Register(
                StringID,
                new CustomItemInfo {
                    category = "tool",
                    fullName = LocalizedName,
                    description = LocalizedDescription,
                    Icon = icon,
                    usable = false,
                    usableWithLMB = false,
                    destroyAtZeroCondition = true,
                    weight = 0.1f,
                    rec = new Recognition(0),
                    onlyHoldInHands = false,
                    qualities = [
                        new(Qualities.Soldering, 20f)
                    ],
                    value = 3,
                    slotRotation = 270.0f,
                    DropPool = DropPool.AllTraders | DropPool.Corpse
                }
            );

            RecipeRegistry.Register(new Recipe {
                INT = 6,
                category = Recipes.RecipeCategory.Tools,
                result = new RecipeResult { id = StringID, amount = 1 },
                items = [
                    new (0.3f){ specificId = "rawcopper", destroyItem = true },
                    new (0.3f){ specificId = "scrapmetal", destroyItem = true },
                    new (0.0f){ specificId = "stick", destroyItem = true },
                    new (0.0f){ quality = "cutting", destroyItem = false }
                ]
            });
        }
    }
}
