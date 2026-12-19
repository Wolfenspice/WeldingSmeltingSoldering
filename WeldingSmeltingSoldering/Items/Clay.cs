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
    /// Defines the raw clay item.
    /// </summary>
    public static class Clay {
        /// <summary>
        /// Unique string ID for the item.
        /// </summary>
        public const string StringID = "rawclay";

        /// <summary>
        /// Standard name for the item.
        /// </summary>
        private const string Name = "Raw Clay";

        /// <summary>
        /// Standard description for the item.
        /// </summary>
        private const string Description = "A chunk of raw clay.";

        /// <summary>
        /// Drop chance when breaking a clay block.
        /// </summary>
        public const float DropChance = 0.15f;

        /// <summary>
        /// The ID of the clay block type from the base game.
        /// </summary>
        public const int BlockId = 15;

        /// <summary>
        /// Registers new items with the <see cref="ItemRegistry"/>.
        /// </summary>
        public static void Register() {
            ItemRegistry.Register(StringID, new CustomItemInfo {
                category = "custom",
                tags = "material",
                fullName = Name,
                description = Description,
                weight = 0.2f,
                combineable = true,
                value = 1,
                rec = new Recognition(1),
                Icon = AssetLoader.LoadEmbeddedSprite("clay.png"),
            });
        }
    }
}
