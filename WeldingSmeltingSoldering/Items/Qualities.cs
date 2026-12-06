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

namespace Wolfenspice.WeldingSmeltingSoldering.Items {
    /// <summary>
    /// Defines common crafting qualities.
    /// </summary>
    public static class Qualities {
        /// <summary>
        /// String indicating welding quality.
        /// </summary>
        public static string Welding { get; private set; } = LocaleRegistry.Get(LocaleConstants.Other, "cqwelding", "Welding");
        /// <summary>
        /// String indicating forge quality.
        /// </summary>
        public static string Forge { get; private set; } = LocaleRegistry.Get(LocaleConstants.Other, "cqforge", "Forge");
        /// <summary>
        /// String indicating soldering quality.
        /// </summary>
        public static string Soldering { get; private set; } = LocaleRegistry.Get(LocaleConstants.Other, "cqsoldering", "Soldering");
        /// <summary>
        /// Heat source quality ID matching the quality ID from the game.
        /// </summary>
        public const string HeatSource = "heatsource";
        /// <summary>
        /// Hammering quality ID matching the quality ID from the game.
        /// </summary>
        public const string Hammering = "hammering";
        /// <summary>
        /// Rippable quality ID matching the quality ID from the game.
        /// </summary>
        public const string Rippable = "rippable";
        /// <summary>
        /// Nails quality ID matching the quality ID from the game.
        /// </summary>
        public const string Nails = "nails";
        /// <summary>
        /// Cutting quality ID matching the quality ID from the game.
        /// </summary>
        public const string Cutting = "cutting";
    }
}
