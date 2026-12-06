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

using HarmonyLib;

namespace Wolfenspice.WeldingSmeltingSoldering {
    /// <summary>
    /// Patches various console methods.
    /// </summary>
    public static class ConsolePatches {

        /// <summary>
        /// Patches <see cref="ConsoleScript.Start"/>.
        /// </summary>
        [HarmonyPatch(typeof(ConsoleScript))]
        public static class ConsolePatch {
            /// <summary>
            /// Patches <see cref="ConsoleScript.Start"/>.
            /// </summary>
            [HarmonyPatch(nameof(ConsoleScript.Start))]
            [HarmonyPostfix]
            private static void StartPatch() {
                ConsoleScript.instance.LogToConsole($"Loaded {PluginInfo.ModName} (v{PluginInfo.ModVersion})");
            }
        }
    }
}
