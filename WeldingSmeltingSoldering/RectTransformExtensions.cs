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

using UnityEngine;

namespace Wolfenspice.WeldingSmeltingSoldering {
    /// <summary>
    /// Provides extensions for RectTransform.
    /// </summary>
    public static class RectTransformExtensions {

        /// <summary>
        /// Determines if two <see cref="RectTransform"/>s overlap.
        /// </summary>
        /// <param name="a">The first transform.</param>
        /// <param name="b">The second transform.</param>
        /// <returns>True if the transforms overlap, false otherwise.</returns>
        public static bool Overlaps(this RectTransform a, RectTransform b) {
            return a.WorldRect().Overlaps(b.WorldRect());
        }

        /// <summary>
        /// Determines if two <see cref="RectTransform"/>s overlap.
        /// </summary>
        /// <param name="a">The first transform.</param>
        /// <param name="b">The second transform.</param>
        /// <param name="allowInverse">True to allow inverse (i.e. negative) dimensions, false otherwise.</param>
        /// <returns>True if the transforms overlap, false otherwise.</returns>
        public static bool Overlaps(this RectTransform a, RectTransform b, bool allowInverse) {
            return a.WorldRect().Overlaps(b.WorldRect(), allowInverse);
        }

        /// <summary>
        /// Gets a rectangle in world coordinates from the provided transform.
        /// </summary>
        /// <param name="rectTransform">The transform.</param>
        /// <returns>The transform in world coordinates.</returns>
        public static Rect WorldRect(this RectTransform rectTransform) {
            Vector3[] corners = new Vector3[4];
            rectTransform.GetWorldCorners(corners);
            // Get the bottom left corner.
            Vector3 position = corners[0];

            Vector2 size = new(
                rectTransform.lossyScale.x * rectTransform.rect.size.x,
                rectTransform.lossyScale.y * rectTransform.rect.size.y
            );

            return new Rect(position, size);
        }
    }

}
