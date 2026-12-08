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
using System.Reflection;
using UnityEngine;

namespace Wolfenspice.WeldingSmeltingSoldering.ProstheticRepairMinigame {
    /// <summary>
    /// Represents the custom prosthetic repair minigame screen. Generated from the
    /// <see href="https://cucorelib-ui.web.app/">CUCoreLib UI builder.</see>
    /// </summary>
    public sealed class ProstheticRepairScreen {

        /// <summary>
        /// The main <see cref="CUCoreUIScreen"/>.
        /// </summary>
        private CUCoreUIScreen? screen;

        /// <summary>
        /// Indicates if the screen is open.
        /// </summary>
        public bool IsOpen => screen != null && screen.IsOpen;

        // The following abuse of reflection is required because CUCoreLib does not provide a friendly way to determine the currently dragged item.
        // This could be achieved with raycast, but there is a potential that redoing the raycast could give a different determination of the currently
        // dragged item than what CUCoreLib actually has as the dragged item. It is also generally wasteful to redo this raycast.
        // This could be avoided if CUCoreLib would provide a read-only property exposing CUCoreUIHandPointer.capturedDrag.
#pragma warning disable S3011

        /// <summary>
        /// The main executing <see cref="CUCoreUIScreen"/> assembly.
        /// </summary>
        private static readonly Assembly CoreAssembly = typeof(CUCoreUIScreen).Assembly;
        /// <summary>
        /// The <see cref="CUCoreUIHandPointer"/> type.
        /// </summary>
        private static readonly System.Type PointerType =
            CoreAssembly.GetType("CUCoreLib.Helpers.CUCoreUIHandPointer")
            ?? throw new System.TypeLoadException("CUCoreUIHandPointer not found.");

        /// <summary>
        /// The "capturedDrag" field on the <see cref="CUCoreUIHandPointer"/> type.
        /// </summary>
        private static readonly FieldInfo CapturedDragField =
            PointerType.GetField("capturedDrag", BindingFlags.Instance | BindingFlags.NonPublic) // NOSONAR S3011 : CUCoreLib does not provide a friendly way to determine the currently dragged item.
            ?? throw new System.MissingFieldException(PointerType.FullName, "capturedDrag");

        /// <summary>
        /// The <see cref="CUCoreUIDragHandle"/> type.
        /// </summary>
        private static readonly System.Type DragHandleType =
            CoreAssembly.GetType("CUCoreLib.Helpers.CUCoreUIDragHandle")
            ?? throw new System.TypeLoadException("CUCoreUIDragHandle not found.");

        /// <summary>
        /// The "Item" field on the <see cref="CUCoreUIDragHandle"/> type.
        /// </summary>
        private static readonly FieldInfo DragItemField =
            DragHandleType.GetField("Item", BindingFlags.Instance | BindingFlags.NonPublic) // NOSONAR S3011 : CUCoreLib does not provide a friendly way to determine the currently dragged item.
            ?? throw new System.MissingFieldException(DragHandleType.FullName, "Item");

#pragma warning restore

        /// <summary>
        /// The <see cref="CUCoreUIHandPointer"/> of the screen.
        /// </summary>
        private Component? handPointer;

        /// <summary>
        /// Creates the screen for the minigame session.
        /// </summary>
        /// <param name="session">The current minigame session.</param>
        public void Open(CUCoreMinigameSession session) {
            screen = session.CreateUIScreen(CUCoreUI.LoadEmbedded("ProstheticRepair.cclui.json"), this);
            screen.SetText("instructions", ProstheticRepairConstants.MinigameInstructions + "\n");
            handPointer = screen.Root.GetComponent(PointerType);
        }

        /// <summary>
        /// The currently dragged item or null if no item is being dragged.
        /// </summary>
        public CUCoreUIItem? CapturedItem {
            get {
                var handle = handPointer == null ? null : CapturedDragField.GetValue(handPointer);
                return handle == null ? null : DragItemField.GetValue(handle) as CUCoreUIItem;
            }
        }

        /// <summary>
        /// Adds an instance of the upper arm template.
        /// </summary>
        /// <returns>The new instance.</returns>
        public CUCoreUIItem? AddUpArm() {
            return screen?.Spawn("uparm");
        }

        /// <summary>
        /// Clears all instances of the upper arm template.
        /// </summary>
        public void ClearUpArms() {
            screen?.ClearSpawned("uparm");
        }

        /// <summary>
        /// Adds an instance of the lower arm template.
        /// </summary>
        /// <returns>The new instance.</returns>
        public CUCoreUIItem? AddLowArm() {
            return screen?.Spawn("lowarm");
        }

        /// <summary>
        /// Clears all instances of the lower arm template.
        /// </summary>
        public void ClearLowArms() {
            screen?.ClearSpawned("lowarm");
        }

        /// <summary>
        /// Adds an instance of the hand template.
        /// </summary>
        /// <returns>The new instance.</returns>
        public CUCoreUIItem? AddHand() {
            return screen?.Spawn("hand");
        }

        /// <summary>
        /// Clears all instances of the hand template.
        /// </summary>
        public void ClearHands() {
            screen?.ClearSpawned("hand");
        }

        /// <summary>
        /// Adds an instance of the upper leg template.
        /// </summary>
        /// <returns>The new instance.</returns>
        public CUCoreUIItem? AddUpLeg() {
            return screen?.Spawn("upleg");
        }

        /// <summary>
        /// Clears all instances of the upper leg template.
        /// </summary>
        public void ClearUpLegs() {
            screen?.ClearSpawned("upleg");
        }

        /// <summary>
        /// Adds an instance of the lower leg template.
        /// </summary>
        /// <returns>The new instance.</returns>
        public CUCoreUIItem? AddLowLeg() {
            return screen?.Spawn("lowleg");
        }

        /// <summary>
        /// Clears all instances of the lower leg template.
        /// </summary>
        public void ClearLowLegs() {
            screen?.ClearSpawned("lowleg");
        }

        /// <summary>
        /// Adds an instance of the foot template.
        /// </summary>
        /// <returns>The new instance.</returns>
        public CUCoreUIItem? AddFoot() {
            return screen?.Spawn("foot");
        }

        /// <summary>
        /// Clears all instances of the foot template.
        /// </summary>
        public void ClearFoots() {
            screen?.ClearSpawned("foot");
        }

        /// <summary>
        /// Adds an instance of the prosthesis hole template.
        /// </summary>
        /// <returns>The new instance.</returns>
        public CUCoreUIItem? AddProsthesisHole() {
            return screen?.Spawn("prosthesisHole");
        }

        /// <summary>
        /// Clears all instances of the prosthesis hole template.
        /// </summary>
        public void ClearProsthesisHoles() {
            screen?.ClearSpawned("prosthesisHole");
        }

        /// <summary>
        /// Adds an instance of the prosthesis fill template.
        /// </summary>
        /// <returns>The new instance.</returns>
        public CUCoreUIItem? AddProsthesisFill() {
            return screen?.Spawn("prosthesisFill");
        }

        /// <summary>
        /// Clears all instances of the prosthesis fill template.
        /// </summary>
        public void ClearProsthesisFills() {
            screen?.ClearSpawned("prosthesisFill");
        }

        /// <summary>
        /// Adds an instance of the placed prosthesis fill template.
        /// </summary>
        /// <returns>The new instance.</returns>
        public CUCoreUIItem? AddProsthesisFillPlaced() {
            return screen?.Spawn("prosthesisFillPlaced");
        }

        /// <summary>
        /// Clears all instances of the placed prosthesis fill template.
        /// </summary>
        public void ClearProsthesisFillPlaced() {
            screen?.ClearSpawned("prosthesisFillPlaced");
        }

        /// <summary>
        /// Adds an instance of the mini laser drill grab template.
        /// </summary>
        /// <returns>The new instance.</returns>
        public CUCoreUIItem? AddMinilaserdrill() {
            return screen?.Spawn("minilaserdrillgrab");
        }

        /// <summary>
        /// Clears all instances of the mini laser drill grab template.
        /// </summary>
        public void ClearMinilaserdrills() {
            screen?.ClearSpawned("minilaserdrillgrab");
        }

        /// <summary>
        /// Adds an instance of the electric welder grab template.
        /// </summary>
        /// <returns>The new instance.</returns>
        public CUCoreUIItem? AddElectricwelder() {
            return screen?.Spawn("electricweldergrab");
        }

        /// <summary>
        /// Clears all instances of the electric welder grab template.
        /// </summary>
        public void ClearElectricwelders() {
            screen?.ClearSpawned("electricweldergrab");
        }
    }
}
