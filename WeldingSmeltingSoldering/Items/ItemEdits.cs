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

using CUCoreLib.Helpers;
using CUCoreLib.Registries;
using System;
using System.Linq;

namespace Wolfenspice.WeldingSmeltingSoldering.Items {
    /// <summary>
    /// Manages modifications to existing in game items and recipes.
    /// </summary>
    public static class ItemEdits {
        /// <summary>
        /// Adds a crafting quality requirement to a recipe.
        /// </summary>
        /// <param name="recipe">Recipe to modify.</param>
        /// <param name="requirement">Crafting quality ID of the requirement to add.</param>
        private static void AddRequirement(Recipe recipe, string requirement, float condition = 0.0f) {
            recipe.items.Add(new(condition) { quality = new(requirement, 1), destroyItem = false });
        }

        /// <summary>
        /// Mods the condition requirement on an existing quality.
        /// </summary>
        /// <param name="recipe">The recipe to alter.</param>
        /// <param name="requirement">The quality requirement identifier to alter.</param>
        /// <param name="condition">The new required condition for the quality.</param>
        private static void ModRequirement(Recipe recipe, string requirement, float condition) {
            foreach (var item in recipe.items.Where(item => item != null && item.quality != null && item.quality.id == requirement)) {
                item.minimumCondition = condition;
            }
        }

        /// <summary>
        /// Items for which any associated recipes should add "soldering" and "heatsource"
        /// requirements.
        /// </summary>
        private static readonly String[] solderingRecipes = [
            "circuitboard",
            "drillrepairkit",
            "flashlight",
            "headlamp",
            "terrainscanner",
            "geigercounter",
            "handcrank",
            "boneweldingtool",
            "peo",
            "minilaserdrill",
            "mediumbattery",
            "largebattery",
            "lrd",
            "aed",
            "manualdefibrillator",
            "minifleshrebuilder",
            "plasmacutter",
            "watch",
            "mp3player",
            "gravbag",
            // Added by Herobrine Prosthetics
            "prosthetic_arm_scrap",
            "prosthetic_leg_scrap",
            "prosthetic_arm_titanium",
            "prosthetic_leg_titanium",
            "augment_steadyhand",
            "augment_powergrip",
            "augment_hacking",
            "augment_powersteps",
            "augment_treadmill",
            "augment_rtg",
            "augment_ballistic",
            "augment_regen",
            "augment_ts",
            "augment_implant_tool",
            "neuromod_painblock",
            "neuromod_crackedpainmod",
            "neuromod_trapdetect",
            "neuromod_sonicscreamer",
            "neuromod_adrenalinesurge",
            "neuromod_lockin",
            "neuromod_sandivistian",
            "neuromod_scanningchip",
            "neuromod_scanningchip",
        ];

        /// <summary>
        /// Recipes for which to modify the heat source requirement to specify a condition.
        /// Now required since a heat source may not be destroyed when it reaches 0% condition.
        /// </summary>
        private static readonly String[] heatsourceRecipes = [
            "fat",
            "biochem",
            "refinedjuice",
            "water",
            "charcoal",
            "bread",
            "pancake",
            "torch",
            "nutrientbar",
            "pemmican",
            "foliagemeal",
            "burger",
            "soup",
        ];

        /// <summary>
        /// Items for which any associated recipes should add "forge" and "hammering" requirements.
        /// </summary>
        private static readonly String[] forgeRecipes = [
            "processedcopper",
            "scraptube",
            "scrappanel",
            "wrench",
            "machete",
            "pickaxe",
            "titaniumslab",
            "titaniumrod",
            "titaniumsheet",
            "titaniumpickaxe",
            "titaniummachete",
            "titaniummultitool",
            "pistol",
            "rifle",
            "shotgun",
        ];

        /// <summary>
        /// Items for which any associated recipes should add "welding" requirements.
        /// </summary>
        private static readonly String[] weldingRecipes = [
            "scubadivinggear",
            "scaffoldingpack",
            "steelprosthesis",
            "peo",
            "plasmacutter",
            // Added by Herobrine Prosthetics
            "prosthetic_arm_scrap",
            "prosthetic_leg_scrap",
            "prosthetic_arm_titanium",
            "prosthetic_leg_titanium",
        ];

        /// <summary>
        /// Tools to add the "welding" attribute to.
        /// </summary>
        private static readonly String[] weldingTools = [
            "minilaserdrill",
        ];

        /// <summary>
        /// Updates existing items and recipes to add new qualities and attributes.
        /// </summary>
        public static void Register() {
            // Add a new recipe for scrap cubes that uses the forge.
            RecipeRegistry.Register(new Recipe {
                INT = 6,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = "scrapcube", amount = 1 },
                items = [
                    new RecipeItem(0.9f){ specificId = "scrapmetal"},
                    new RecipeItem(0.0f){ quality = new(Qualities.Forge, 1), destroyItem = false },
                    new RecipeItem(0.0f){ quality = new(Qualities.Hammering, 1), destroyItem = false},
                ]
            });

            // Add new recipes for making bowls.
            RecipeRegistry.Register(new Recipe {
                INT = 5,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = "soup", amount = 1, resultCondition = 0.0f },
                items = [
                    new(0.0f){specificId = "scrappanel"},
                    new(0.0f){quality = new(Qualities.Hammering, 1), destroyItem = false},
                ]
            });
            RecipeRegistry.Register(new Recipe {
                INT = 4,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = "soup", amount = 1, resultCondition = 0.0f },
                items = [
                    new(0.9f){specificId = "rawclay"},
                    new(0.0f){quality = new(Qualities.HeatSource, 5), destroyItem = false},
                ]
            });

            // Update existing recipes to require soldering and heat.
            foreach (var recipeId in solderingRecipes) {
                CUCoreUtils.EditRecipe(recipeId, recipe => {
                    AddRequirement(recipe, Qualities.Soldering);
                    AddRequirement(recipe, Qualities.HeatSource, 0.05f);
                });
            }

            // Update existing recipes to require heatsource with >0% condition.
            foreach (var recipeId in heatsourceRecipes) {
                CUCoreUtils.EditRecipe(recipeId, recipe => {
                    ModRequirement(recipe, Qualities.HeatSource, 0.05f);
                });
            }

            // Update existing recipes to require forge and hammering.
            foreach (var recipeId in forgeRecipes) {
                CUCoreUtils.EditRecipe(recipeId, recipe => {
                    AddRequirement(recipe, Qualities.Forge, 0.05f);
                    AddRequirement(recipe, Qualities.Hammering);
                });
            }

            // Update existing recipes to require welding.
            foreach (var recipeId in weldingRecipes) {
                CUCoreUtils.EditRecipe(recipeId, recipe => {
                    AddRequirement(recipe, Qualities.Welding, 0.05f);
                });
            }

            // Add welding quality to existing tools and make them slightly more powerful.
            foreach (var toolId in weldingTools) {
                CUCoreUtils.EditVanillaItem(toolId, item => {
                    item.qualities.Add(new CraftingQuality(Qualities.Welding, 40f));
                    item.weight -= 0.2f;
                });
            }
        }
    }
}
