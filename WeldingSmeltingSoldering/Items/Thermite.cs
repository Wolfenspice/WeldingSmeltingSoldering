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
using System.Linq;
using UnityEngine;
using Wolfenspice.WeldingSmeltingSoldering.Items.Components;
using Wolfenspice.WeldingSmeltingSoldering.Locale;

namespace Wolfenspice.WeldingSmeltingSoldering.Items {

    public static class Thermite {

        /// <summary>
        /// Locale string for being unable to ignite the thermite without a firestarter.
        /// </summary>
        private static readonly string NoFirestarter = LocaleRegistry.Get(LocaleConstants.Other, "nofirestarter", "Need a fire starter to ignite this.");

        /// <summary>
        /// Locale string for being unable to ignite the thermite without a firestarter.
        /// </summary>
        private static readonly string ThermiteNotUnderstand = LocaleRegistry.Get(LocaleConstants.Other, "thermitenotunderstand", "Huh?");

        /// <summary>
        /// Cache key of the welding complete audio clip.
        /// </summary>
        public const string ThermiteBurningClipCache = PluginInfo.ModGUID + ".thermiteBurning";

        /// <summary>
        /// Frames for the animated burning effect.
        /// </summary>
        private static readonly Sprite[] thermiteBurnFrames = SpriteAnimator.LoadFrames("thermiteBurn", 16);

        public static void Register() {
            ThermiteBurning.Register();
            ThermitePowder.Register();
            VolatileThermiteBurning.Register();
            VolatileThermitePowder.Register();
        }

        /// <summary>
        /// Registers thermite powder items with the <see cref="ItemRegistry"/>.
        /// </summary>
        /// <param name="id">ID of the item.</param>
        /// <param name="name">Name of the item.</param>
        /// <param name="description">Description of the item.</param>
        /// <param name="icon">Icon for the item.</param>
        /// <param name="burningID">ID of the associated burning thermite item.</param>
        /// <param name="conditionLoss">How much condition is subtracted for placing the thermite and igniting it.</param>
        internal static void RegisterPowder(string id, string name, string description, string icon, string burningID, float conditionLoss) {
            ItemRegistry.Register(id, new CustomItemInfo {
                category = "custom",
                tags = "material",
                fullName = name,
                description = description,
                weight = 0.2f,
                combineable = true,
                value = 15,
                rec = new Recognition(10),
                slotRotation = 270.0f,
                DropPool = DropPool.None,
                WorldSpawnPerChunk = 0.0f,
                Icon = AssetLoader.LoadEmbeddedSprite(icon),
                usable = true,
                useAction = (body, item) => {
                    TryIgniteThermite(body, item, burningID, conditionLoss);
                }
            });
        }

        /// <summary>
        /// Registers a burning thermite item.
        /// </summary>
        /// <param name="id">ID of the item.</param>
        /// <param name="name">Name of the item.</param>
        /// <param name="description">Description of the item.</param>
        /// <param name="icon">Icon for the item.</param>
        /// <param name="damagePerTick">Damage dealt per tick.</param>
        /// <param name="lifetime">Total lifetime once created.</param>
        internal static void RegisterThermiteBurning(string id, string name, string description, string icon, float damagePerTick, float lifetime) {
            ItemRegistry.Register(
                id,
                new CustomItemInfo {
                    category = "custom",
                    fullName = name,
                    description = description,
                    Icon = AssetLoader.LoadEmbeddedSprite(icon),
                    usable = false,
                    usableWithLMB = false,
                    destroyAtZeroCondition = true,
                    weight = 0.1f,
                    rec = new Recognition(10),
                    tags = "cangetwet",
                    value = 0,
                    untradeable = true,
                    CustomData =
                    {
                    // WarmthComponent
                    ["warmth"] = 0.25f,
                    ["warmthRange"] = 90.0f,
                    // FireComponent
                    ["lightSize"] = 1.0f,
                    ["lightIntensity"] = damagePerTick,
                    ["lightA"] = 2.0f,
                    ["audioVolume"] = 4.0f,
                    ["audioclip"] = ThermiteBurningClipCache,
                    // SpriteAnimatorComponent
                    ["frames"] = thermiteBurnFrames,
                    ["framesPerSecond"] = 30.0f,
                    ["addEffect"] = true,
                    // ThermiteBurnComponent
                    ["damagePerTick"] = damagePerTick,
                    ["lifetime"] = lifetime,
                    },
                    DropPool = DropPool.None,
                    WorldSpawnPerChunk = 0.0f
                }
                .AddSpawnComponent<WarmthComponent>()
                .AddSpawnComponent<FireComponent>()
                .AddSpawnComponent<SpriteAnimatorComponent>()
                .AddSpawnComponent<PreventHoldingComponent>()
                .AddSpawnComponent<ThermiteBurnComponent>()
            );
        }

        /// <summary>
        /// Attempts to ignite the thermite that the player used.
        /// </summary>
        /// <param name="body">Body of the player.</param>
        /// <param name="item">Thermite item.</param>
        /// <param name="burningID">ID of the burning item to place.</param>
        /// <param name="ConditionLoss">How much condition should be subtracted from the used thermite.</param>
        internal static void TryIgniteThermite(Body body, Item item, string burningID, float ConditionLoss) {
            if (item != null && body != null) {
                if (!body.GetAllItemsThorough().Any(item => item.Stats.qualities.Any(qual => qual.id == Qualities.Firestarter))) {
                    body.talker.Talk(NoFirestarter);
                    return;
                }
                if (body.skills.INT < 10) {
                    body.talker.Talk(ThermiteNotUnderstand);
                    return;
                }
                CustomInstantiate.InstantiateReturn(burningID, body.transform.position - (Vector3.up * 0.2f), Quaternion.identity);
                float newCondition = item.condition - ConditionLoss;
                item.condition = newCondition < 0.02f ? 0.0f : newCondition;
            }
        }

    }

    /// <summary>
    /// Defines the thermite item dropped when using thermite powder.
    /// </summary>
    public static class ThermiteBurning {
        /// <summary>
        /// Unique string ID for the item.
        /// </summary>
        public const string StringID = "thermiteburning";

        /// <summary>
        /// Standard name for the item.
        /// </summary>
        private const string Name = "Ignited Thermite";

        /// <summary>
        /// Standard description for the item.
        /// </summary>
        private const string Description = "Ignited thermite powder. Don't stand too close.";

        /// <summary>
        /// Registers the burning thermite item.
        /// </summary>
        public static void Register() {
            Thermite.RegisterThermiteBurning(StringID, Name, Description, "thermiteburning.png", 8.0f, 30.0f);
        }
    }

    /// <summary>
    /// Defines the thermite item.
    /// </summary>
    public static class ThermitePowder {
        /// <summary>
        /// Unique string ID for the item.
        /// </summary>
        public const string StringID = "thermitepowder";

        /// <summary>
        /// Standard name for the item.
        /// </summary>
        private const string Name = "Thermite";

        /// <summary>
        /// Standard description for the item.
        /// </summary>
        private const string Description = "A volatile mixture of various metals. Produces a high-energy exothermic reaction once ignited.";

        /// <summary>
        /// How much item condition is reduced when placing the thermite.
        /// </summary>
        private const float ConditionLoss = 0.5f;

        /// <summary>
        /// Registers new items with the <see cref="ItemRegistry"/>.
        /// </summary>
        internal static void Register() {
            Thermite.RegisterPowder(StringID, Name, Description, "thermitepowder.png", ThermiteBurning.StringID, ConditionLoss);

            RecipeRegistry.Register(new Recipe {
                INT = 11,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = StringID, amount = 1 },
                items = [
                    new(0.9f){specificId = "scrapmetal", destroyItem = true},
                    new(0.9f){specificId = "flammablepowder", destroyItem = true},
                    new(0.9f){isLiquid = true, specificId = "biochem", minimumCondition = 10f},
                    new(0.0f){quality = new(Qualities.Hammering, 3), destroyItem = false},
                ]
            });
        }
    }

    /// <summary>
    /// Defines the thermite item dropped when using volatile thermite powder.
    /// </summary>
    public static class VolatileThermiteBurning {
        /// <summary>
        /// Unique string ID for the item.
        /// </summary>
        public const string StringID = "volatilethermiteburning";

        /// <summary>
        /// Standard name for the item.
        /// </summary>
        private const string Name = "Ignited Thermite";

        /// <summary>
        /// Standard description for the item.
        /// </summary>
        private const string Description = "Highly volatile thermite powder. The heat is immense.";

        public static void Register() {
            Thermite.RegisterThermiteBurning(StringID, Name, Description, "volatilethermiteburning.png", 20.0f, 30.0f);
        }
    }

    /// <summary>
    /// Defines the volatile thermite item.
    /// </summary>
    public static class VolatileThermitePowder {
        /// <summary>
        /// Unique string ID for the item.
        /// </summary>
        public const string StringID = "volatilethermitepowder";

        /// <summary>
        /// Standard name for the item.
        /// </summary>
        private const string Name = "Volatile Thermite";

        /// <summary>
        /// Standard description for the item.
        /// </summary>
        private const string Description = "An especially volatile mixture of various metals. Produces a high-energy exothermic reaction once ignited.";

        /// <summary>
        /// How much item condition is reduced when placing the thermite.
        /// </summary>
        private const float ConditionLoss = 0.33f;

        /// <summary>
        /// Registers new items with the <see cref="ItemRegistry"/>.
        /// </summary>
        internal static void Register() {
            Thermite.RegisterPowder(StringID, Name, Description, "volatilethermitepowder.png", VolatileThermiteBurning.StringID, ConditionLoss);

            RecipeRegistry.Register(new Recipe {
                INT = 12,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = StringID, amount = 1 },
                items = [
                    new(0.9f){specificId = "scrapmetal", destroyItem = true},
                    new(0.9f){specificId = "ilmenitechunk", destroyItem = true},
                    new(0.0f){specificId = "flammablepowder", destroyItem = true},
                    new(0.9f){isLiquid = true, specificId = "biochem", minimumCondition = 10f},
                    new(0.0f){quality = new(Qualities.Hammering, 5), destroyItem = false},
                ]
            });

            RecipeRegistry.Register(new Recipe {
                INT = 12,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = StringID, amount = 1 },
                items = [
                    new(0.2f){specificId = ThermitePowder.StringID, destroyItem = true},
                    new(0.9f){specificId = "ilmenitechunk", destroyItem = true},
                    new(0.0f){quality = new(Qualities.Hammering, 5), destroyItem = false},
                ]
            });
        }
    }
}
