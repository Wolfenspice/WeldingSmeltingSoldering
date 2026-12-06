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
using Wolfenspice.WeldingSmeltingSoldering.Locale;

namespace Wolfenspice.WeldingSmeltingSoldering.ProstheticRepairMinigame {
    /// <summary>
    /// Constants for the prosthetic repair minigame.
    /// </summary>
    public static class ProstheticRepairConstants {

        /// <summary>
        /// Cache key of the welding loop audio clip.
        /// </summary>
        public const string WeldingLoopClipCache = PluginInfo.ModGUID + ".weldingLoop";

        /// <summary>
        /// Cache key of the welding complete audio clip.
        /// </summary>
        public const string WeldCompleteClipCache = PluginInfo.ModGUID + ".weldComplete";

        /// <summary>
        /// Locale string for being unable to repair a limb due to lacking the intelligence requirement.
        /// </summary>
        public static readonly string CannotUseWelder = LocaleRegistry.Get(LocaleConstants.Other, "weldercannotuse", "Hmm... not sure how to fix this.");

        /// <summary>
        /// Locale string for being unable to repair a limb due to lacking a welding tool.
        /// </summary>
        public static readonly string NeedAWelder = LocaleRegistry.Get(LocaleConstants.Other, "welderneeded", "Need a welding tool to repair this.");

        /// <summary>
        /// Locale string for being unable to repair a limb due to the welding tool having a dead battery.
        /// </summary>
        public static readonly string WelderBatteryIsDead = LocaleRegistry.Get(LocaleConstants.Other, "welderbatterydead", "The welder's battery is dead.");

        /// <summary>
        /// Locale string for being unable to repair a limb due to the welding tool needing a battery.
        /// </summary>
        public static readonly string WelderNoBattery = LocaleRegistry.Get(LocaleConstants.Other, "weldernobattery", "The welder needs a battery.");

        /// <summary>
        /// Locale string for the minigame instruction text.
        /// </summary>
        public static readonly string MinigameInstructions = LocaleRegistry.Get(LocaleConstants.Other, "minigameinstructions", "Drag the patch over a damaged area, then weld it in place.\n");
    }
}
