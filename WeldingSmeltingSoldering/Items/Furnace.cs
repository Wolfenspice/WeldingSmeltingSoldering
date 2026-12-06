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
    /// Defines the furnace item.
    /// </summary>
    public static class Furnace {
        /// <summary>
        /// Unique string ID for the item.
        /// </summary>
        public const string StringID = "clayfurnace";

        /// <summary>
        /// Standard name for the item.
        /// </summary>
        private const string Name = "Clay Furnace";

        /// <summary>
        /// Standard description for the item.
        /// </summary>
        private const string Description = "A primitive furnace made from clay.";

        /// <summary>
        /// Localized name for the item.
        /// </summary>
        private static string LocalizedName => LocaleRegistry.Get(LocaleConstants.Item, StringID, Name);

        /// <summary>
        /// Localized description for the item.
        /// </summary>
        private static string LocalizedDescription => LocaleRegistry.Get(LocaleConstants.Item, StringID + LocaleConstants.Dsc, Description);

        /// <summary>
        /// Frames for the animated furnace effect.
        /// </summary>
        private static readonly Sprite[] furnaceEffectFrames = SpriteAnimator.LoadFrames("furnace", 19);

        /// <summary>
        /// Registers new items with the <see cref="ItemRegistry"/> and recipes with the <see cref="RecipeRegistry"/>.
        /// </summary>
        public static void Register() {
            var icon = AssetLoader.LoadEmbeddedSprite("furnace.png");

            ItemRegistry.Register(
                StringID,
                new CustomItemInfo {
                    category = "custom",
                    fullName = LocalizedName,
                    description = LocalizedDescription,
                    decayMinutes = 30f,
                    Icon = icon,
                    usable = false,
                    usableWithLMB = false,
                    destroyAtZeroCondition = true,
                    weight = 10f,
                    rec = new Recognition(0),
                    onlyHoldInHands = true,
                    qualities = [
                        new(Qualities.Forge, 50f),
                        new(Qualities.HeatSource, 50f),
                    ],
                    tags = "cangetwet",
                    value = 0,
                    untradeable = true,
                    useAction = (body, item) => body.DropItem(item),
                    CustomData =
                    {
                        ["warmth"] = 0.1f,
                        ["warmthRange"] = 4.0f,
                        ["frames"] = furnaceEffectFrames,
                        ["framesPerSecond"] = 12.0f
                    },
                }
                .AddSpawnComponent<WarmthComponent>()
                .AddSpawnComponent<FireComponent>()
                .AddSpawnComponent<SpriteAnimatorComponent>()
                .AddSpawnComponent<PreventHoldingComponent>()
            );

            RecipeRegistry.Register(new Recipe {
                INT = 2,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = StringID, amount = 1 },
                items = [
                    new RecipeItem(0.9f){ specificId = Clay.StringID, destroyItem = true},
                    new RecipeItem(0.9f){ specificId = Clay.StringID, destroyItem = true},
                    new RecipeItem(0.9f){ specificId = Clay.StringID, destroyItem = true},
                    new RecipeItem(0.5f){ specificId = "campfire", destroyItem = true},
                ]
            });
        }
    }
}
