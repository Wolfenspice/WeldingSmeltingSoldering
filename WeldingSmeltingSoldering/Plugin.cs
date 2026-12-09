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

using BepInEx;
using CUCoreLib.Helpers;
using HarmonyLib;
using System.IO;
using Wolfenspice.WeldingSmeltingSoldering.Items;
using Wolfenspice.WeldingSmeltingSoldering.ProstheticRepairMinigame;

namespace Wolfenspice.WeldingSmeltingSoldering {
    /// <summary>
    /// Defines the main plugin for the mod.
    /// </summary>
    [BepInPlugin(PluginInfo.ModGUID, PluginInfo.ModName, PluginInfo.ModVersion)]
    [BepInDependency("net.cucorelib")]
    // Load this mod after a few known mods that alter recipes.
    [BepInDependency("org.bepinex.plugins.qol_unknown", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("com.Canyue.CasualtieCraft", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("com.mayzmae.milkyrecipes", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("com.a4kk.moreRepairRecipesAndCustomItems", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(DependencyConstants.HerobrineProsthetics, BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin {

        private readonly Harmony harmony = new(PluginInfo.ModGUID);
        public static Plugin? Instance { get; private set; } = null;

        /// <summary>
        /// Invoked when the plugin is initialized.
        /// </summary>
        public void Awake() {
            WeldingSmeltingSoldering.Logger.Initialize(base.Logger);
            Instance = this;
            var bepinexRoot = new DirectoryInfo(Path.GetDirectoryName(Info.Location)).Parent.Parent;
            if (bepinexRoot.Name.ToLower() != "bepinex") {
                WeldingSmeltingSoldering.Logger.LogError(
                    $"Unexpected BepInEx root directory: {bepinexRoot.FullName}. WeldingSmeltingSoldering must be " +
                    "installed as 'Casualties Unknown/BepInEx/plugins/WeldingSmeltingSoldering/WeldingSmeltingSoldering.dll'."
                );
            }
            else {
                try {
                    AssetLoader.CacheAudioClip(ProstheticRepairConstants.WeldingLoopClipCache, AssetLoader.LoadEmbeddedAudio("welding.mp3"));
                    AssetLoader.CacheAudioClip(ProstheticRepairConstants.WeldCompleteClipCache, AssetLoader.LoadEmbeddedAudio("metalting.mp3"));
                    Clay.Register();
                    Furnace.Register();
                    SolderingIron.Register();
                    FurnacePack.Register();
                    ElectricStove.Register();
                    ElectricWelder.Register();
                    ItemEdits.Register();

                    harmony.PatchAll();
                    WeldingSmeltingSoldering.Logger.LogInfo($"Plugin '{PluginInfo.ModName}' is loaded!");
                }
                catch (System.Exception ex) {
                    WeldingSmeltingSoldering.Logger.LogError($"Failed to initialize {PluginInfo.ModName}:{ex.Message}\n\n{ex.StackTrace}");
                }
            }
        }
    }
}
