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

using BepInEx.Logging;

namespace Wolfenspice.WeldingSmeltingSoldering {
    /// <summary>
    /// Provides logging throughout the mod.
    /// </summary>
    public static class Logger {

        /// <summary>
        /// Logging provider instance.
        /// </summary>
        private static ManualLogSource? instance;

        /// <summary>
        /// Initializes the logger.
        /// </summary>
        /// <param name="logger">Logging source to use.</param>
        public static void Initialize(ManualLogSource logger) {
            instance = logger;
        }

        /// <summary>
        /// Logs a message at the debug level.
        /// </summary>
        /// <param name="message">Message to log.</param>
        public static void LogDebug(string message) {
            instance?.LogDebug(message);
        }

        /// <summary>
        /// Logs a message at the info level.
        /// </summary>
        /// <param name="message">Message to log.</param>
        public static void LogInfo(string message) {
            instance?.LogInfo(message);
        }

        /// <summary>
        /// Logs a message at the warning level.
        /// </summary>
        /// <param name="message">Message to log.</param>
        public static void LogWarning(string message) {
            instance?.LogWarning(message);
        }

        /// <summary>
        /// Logs a message at the error level.
        /// </summary>
        /// <param name="message">Message to log.</param>
        public static void LogError(string message) {
            instance?.LogError(message);
        }
    }
}
