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

using System.Linq;
using UnityEngine;

namespace Wolfenspice.WeldingSmeltingSoldering {
    /// <summary>
    /// Utilities for UnityEngine components.
    /// </summary>
    public static class ComponentUtils {

        /// <summary>
        /// Copies an existing component from one game object to another. Uses reflection to iterate over
        /// available fields and copy their values onto the destination component.
        /// </summary>
        /// <typeparam name="T">Type of component to copy.</typeparam>
        /// <param name="original">Original component to copy.</param>
        /// <param name="destination">Destination game object.</param>
        /// <param name="exclusions">Fields to exclude.</param>
        /// <returns>The new component or null if the copy failed.</returns>
        public static T? Copy<T>(T original, GameObject destination, params string[] exclusions) where T : Component {
            var type = original.GetType();
            var copy = destination.AddComponent(type);

            // Copy fields
            var fields = type.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).Where(field => !exclusions.Any(ex => field.Name == ex));
            foreach (var field in fields) {
                try {
                    field.SetValue(copy, field.GetValue(original));
                }
                catch {
                    Logger.LogWarning($"Could not copy {field.Name}.");
                }
            }

            // Copy properties
            var props = type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).Where(prop => !exclusions.Any(ex => prop.Name == ex));
            foreach (var prop in props) {
                if (prop.CanWrite && prop.Name != "name") // 'name' is often read-only or special
                {
                    try {
                        prop.SetValue(copy, prop.GetValue(original, null), null);
                    }
                    catch {
                        Logger.LogWarning($"Could not copy {prop.Name}.");
                    }
                }
            }

            return copy as T;
        }
    }
}
