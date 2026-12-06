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
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Wolfenspice.WeldingSmeltingSoldering.Items;

namespace Wolfenspice.WeldingSmeltingSoldering.ProstheticRepairMinigame {
    /// <summary>
    /// Defines the custom prosthetic repair minigame that replaces the standard
    /// repair minigame.
    /// </summary>
    public class ProstheticRepairMinigameOverride : CUCoreMinigameDefinition {

        /// <summary>
        /// The main repair minigame screen.
        /// </summary>
        private readonly ProstheticRepairScreen repairScreen;

        /// <summary>
        /// True if the art used should be the minilaser, false to use fallback art.
        /// </summary>
        private readonly bool haveMiniLaser;

        /// <summary>
        /// The item used as the repair material.
        /// </summary>
        private readonly Item repairMaterial;

        /// <summary>
        /// The item used for welding.
        /// </summary>
        private readonly Item weldItem;

        /// <summary>
        /// The amount of the weld quality on the welding tool. Used to determine
        /// how much condition to remove per plate added.
        /// </summary>
        private readonly float weldQuality;

        /// <summary>
        /// The limb for which the repair is being performed.
        /// </summary>
        private readonly Limb limb;

        /// <summary>
        /// The number of plates available to perform the repair.
        /// </summary>
        private readonly int fillCount;

        /// <summary>
        /// The number of holes that would be placed at 100% limb damage.
        /// </summary>
        private readonly int maxHoles;

        /// <summary>
        /// The number of holes to make.
        /// </summary>
        private readonly int holesToMake;

        /// <summary>
        /// All of the created hole UI items.
        /// </summary>
        private readonly List<CUCoreUIItem> holes = [];

        /// <summary>
        /// All of the created plate UI items.
        /// </summary>
        private readonly List<CUCoreUIItem> plates = [];

        /// <summary>
        /// Represents a plate that has been placed and not yet welded.
        /// </summary>
        private sealed class PlacedPlate(CUCoreUIItem item) {
            /// <summary>
            /// The placed plate UI item.
            /// </summary>
            public readonly CUCoreUIItem Item = item;

            /// <summary>
            /// The amount of time spent welding the plate.
            /// </summary>
            public float TimeWelded = 0.0f;
        }

        /// <summary>
        /// The plates that have been placed over damage holes and not yet welded.
        /// </summary>
        private readonly List<PlacedPlate> placedPlates = [];

        /// <summary>
        /// The number of welded plates.
        /// </summary>
        private int weldedPlates = 0;

        /// <summary>
        /// The audio source used to play the welding sound effect loop.
        /// </summary>
        private AudioSource? weldSource;

        /// <summary>
        /// The audio clip of the welding sound effect.
        /// </summary>
        private readonly AudioClip? weldClip;

        /// <summary>
        /// The audio clip of the sound to play when welding a plate completes.
        /// </summary>
        private readonly AudioClip? weldCompleteClip;

        /// <summary>
        /// The additional pitch offset to apply to the sound played when a
        /// plate is placed. Replicates the sound effect behavior from
        /// the original prosthetic repair minigame.
        /// </summary>
        private float patchPitch = 0.0f;

        /// <summary>
        /// The welding tool UI item.
        /// </summary>
        private CUCoreUIItem? weldingTool;

        /// <summary>
        /// The UI element name of the contact patch on the welder tool,
        /// used to determine if the end of the tool is overlapping a
        /// plate to be welded.
        /// </summary>
        private string weldingContactItemID = "";

        /// <summary>
        /// The UI element name of the sparks animation on the welder tool.
        /// </summary>
        private string weldingSparksItemID = "";

        /// <summary>
        /// Animator used to animate the welding effect.
        /// </summary>
        private readonly SpriteAnimator weldingEffectAnimator;

        /// <summary>
        /// Frames for the animated welding effect.
        /// </summary>
        private static readonly Sprite[] weldingEffectFrames = SpriteAnimator.LoadFrames("welding_effect", 20);

        /// <summary>
        /// Reference to the last grabbed item. Used to determine when an
        /// item is grabbed and when it is dropped.
        /// </summary>
        private CUCoreUIItem? grabbedItem;

        /// <summary>
        /// Represents a full alpha, pure white color.
        /// </summary>
        private readonly Color32 white = new(255, 255, 255, 255);

        /// <summary>
        /// Represents an orange-ish color used to convey
        /// that the plate is being welded.
        /// </summary>
        private readonly Color32 orange = new(251, 84, 43, 255);

        /// <summary>
        /// Represents a blue-is color used to convey that
        /// the plate has been welded.
        /// </summary>
        private readonly Color32 blue = new(43, 212, 251, 255);

        /// <summary>
        /// Constructs a <see cref="ProstheticRepairMinigameOverride"/>.
        /// </summary>
        /// <param name="repairMaterial">Item instance of the repair material used to start the minigame.</param>
        /// <param name="weldItem">Item instance of the welding tool selected for the minigame.</param>
        /// <param name="limb">Limb for which the repair is being performed.</param>
        public ProstheticRepairMinigameOverride(Item repairMaterial, Item weldItem, Limb limb) {
            repairScreen = new();
            this.repairMaterial = repairMaterial;
            this.weldItem = weldItem;
            this.limb = limb;
            haveMiniLaser = weldItem.id == "minilaserdrill";
            weldQuality = weldItem.Stats.qualities.FirstOrDefault(quality => quality.id == Qualities.Welding).amount;
            maxHoles = 10;
            fillCount = Mathf.CeilToInt(repairMaterial.condition * maxHoles);
            holesToMake = Mathf.FloorToInt(maxHoles * (1.0f - (this.limb.muscleHealth * 0.01f)));
            weldClip = AssetLoader.GetCachedAudioClip(ProstheticRepairConstants.WeldingLoopClipCache);
            weldCompleteClip = AssetLoader.GetCachedAudioClip(ProstheticRepairConstants.WeldCompleteClipCache);
            weldingEffectAnimator = new(weldingEffectFrames, 30.0f);
        }

        /// <summary>
        /// Generates the limb artwork based on which limb is being repaired (arm, hand, foot, etc.)
        /// </summary>
        /// <returns>The limb artwork.</returns>
        private CUCoreUIItem? GetLimbArtwork() {
            CUCoreUIItem? limbArtwork = null;
            switch (limb.name.ToLower()) {
                case ("uparmf"):
                case ("uparmb"):
                    limbArtwork = repairScreen.AddUpArm();
                    break;
                case ("downarmf"):
                case ("downarmb"):
                    limbArtwork = repairScreen.AddLowArm();
                    break;
                case ("handf"):
                case ("handb"):
                    limbArtwork = repairScreen.AddHand();
                    break;
                case ("thighf"):
                case ("thighb"):
                    limbArtwork = repairScreen.AddUpLeg();
                    break;
                case ("crusf"):
                case ("crusb"):
                    limbArtwork = repairScreen.AddLowLeg();
                    break;
                case ("footf"):
                case ("footb"):
                    limbArtwork = repairScreen.AddFoot();
                    break;
                default:
                    break;
            }
            return limbArtwork;
        }

        /// <summary>
        /// Sets the welding tool artwork.
        /// </summary>
        private void SetWeldingTool() {
            if (haveMiniLaser) {
                weldingTool = repairScreen.AddMinilaserdrill();
                weldingContactItemID = "minilaserdrillcontact";
                weldingSparksItemID = "minilaserdrillsparks";
            }
            else {
                weldingTool = repairScreen.AddElectricwelder();
                weldingContactItemID = "electricweldercontact";
                weldingSparksItemID = "electricweldersparks";
            }
        }

        /// <summary>
        /// Adds the damage holes.
        /// </summary>
        /// <param name="positions">Positions at which damage holes can be placed.</param>
        /// <returns>True if all damage holes were placed, false otherwise.</returns>
        private bool AddDamageHoles(List<Vector2> positions) {
            for (int i = 0; i < holesToMake; i++) {
                var newHole = repairScreen.AddProsthesisHole();
                if (newHole != null) {
                    var transform = newHole.Root.transform;
                    var rect = newHole.Root.GetComponent<RectTransform>();
                    bool placed = false;
                    while (!placed) {
                        transform.localPosition = positions[Random.Range(0, positions.Count)];
                        placed = !holes.Any(existingHole => rect.Overlaps(existingHole.Root.GetComponent<RectTransform>()));
                    }
                    float scale = Random.Range(0.8f, 1.2f);
                    transform.localScale = new Vector2((Random.value > 0.5f) ? scale : -scale, (Random.value > 0.5f) ? scale : -scale);
                    transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0.0f, 360.0f));
                    holes.Add(newHole);
                }
                else {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Adds the repair plates.
        /// </summary>
        /// <returns>True if all repair plates were added properly, false otherwise.</returns>
        private bool AddFillPlates() {
            for (int i = 0; i < fillCount; i++) {
                var fill = repairScreen.AddProsthesisFill();
                var transform = fill?.Root.transform;
                if (fill != null && transform != null) {
                    plates.Add(fill);
                    transform.localPosition = new Vector2(transform.localPosition.x + Random.Range(-50f, 50f), transform.localPosition.y + Random.Range(-50f, 50f));
                    transform.localScale = new Vector2((Random.value > 0.5f) ? 1f : -1f, (Random.value > 0.5f) ? 1f : -1f);
                }
            }
            return plates.Count == fillCount;
        }

        /// <summary>
        /// Starts the minigame.
        /// </summary>
        /// <param name="session">The active minigame session.</param>
        public override void Start(CUCoreMinigameSession session) {
            // Open the repair screen
            repairScreen.Open(session);
            // Add the limb artwork
            CUCoreUIItem? limbArtwork = GetLimbArtwork();
            if (limbArtwork == null) {
                Logger.LogError("Failed to initialize minigame: Unable to create limb element.");
                session.Cancel();
                return;
            }
            // Add the welding tool
            SetWeldingTool();
            if (weldingTool == null) {
                Logger.LogError("Failed to initialize minigame: Unable to create welding tool element.");
                session.Cancel();
                return;
            }
            weldingTool.SetVisible(weldingContactItemID, false);
            weldingTool.SetVisible(weldingSparksItemID, false);
            // Determine valid positions for damage holes
            List<Vector2>? pixelPositions = GetArtworkPixelPositions(limbArtwork);
            if (pixelPositions == null || pixelPositions.Count == 0) {
                Logger.LogError("Failed to initialize minigame: Unable to determine viable damage hole positions.");
                session.Cancel();
                return;
            }
            // Add damage holes
            if (!AddDamageHoles(pixelPositions)) {
                Logger.LogError("Failed to initialize minigame: Unable to create damage hole element.");
                session.Cancel();
                return;
            }

            // Add fill plates
            if (!AddFillPlates()) {
                Logger.LogError("Failed to initialize minigame: Unable to create fill plate elements.");
                session.Cancel();
            }
        }

        /// <summary>
        /// Gets the positions in which damage holes can be placed by inspecting the artwork
        /// for the limb.
        /// </summary>
        /// <param name="limb">The limb UI element.</param>
        /// <returns>All possible pixel positions in which a damage hole may be placed.</returns>
        private List<Vector2>? GetArtworkPixelPositions(CUCoreUIItem limb) {
            var image = limb.Root.GetComponent<Image>();
            var sprite = image?.sprite;
            if (limb == null || image == null || sprite == null) {
                return null;
            }
            var texture = sprite.texture;
            if (!texture.isReadable) {
                return null;
            }
            var rect = image.rectTransform.rect;
            var spriteRect = sprite.rect;
            if (rect.width <= 0f || rect.height <= 0f || spriteRect.width <= 0f || spriteRect.height <= 0f) {
                return null;
            }
            var parent = limb.Root.transform.parent;
            if (parent == null) {
                return null;
            }

            var scaleX = rect.width / spriteRect.width;
            var scaleY = rect.height / spriteRect.height;
            if (image.preserveAspect) {
                scaleX = scaleY = Mathf.Min(scaleX, scaleY);
            }
            var drawnSize = new Vector2(spriteRect.width * scaleX, spriteRect.height * scaleY);
            var drawnMin = rect.center - drawnSize * 0.5f;
            var textureRect = sprite.textureRect;
            var textureX = Mathf.RoundToInt(textureRect.x);
            var textureY = Mathf.RoundToInt(textureRect.y);
            var pixelWidth = Mathf.RoundToInt(spriteRect.width);
            var pixelHeight = Mathf.RoundToInt(spriteRect.height);
            var pixels = texture.GetPixels32();

            List<Vector2> positions = [];

            // Pixels away from the edges to make sure that patch plates
            // will be weldable. Otherwise, the player may not be able to
            // drag the welding tool close enough to the plate.
            const int safetyZone = 30;

            for (int y = 0; y < pixelHeight; y++) {
                for (int x = 0; x < pixelWidth; x++) {
                    var texturePixelX = textureX + x;
                    var texturePixelY = textureY + y;
                    // Exclude the safety zone, transparent pixels, and solid white pixels.
                    if (
                        x < safetyZone ||
                        x >= pixelWidth - safetyZone ||
                        y < safetyZone ||
                        y >= pixelHeight - safetyZone ||
                        texturePixelX >= texture.width ||
                        texturePixelY >= texture.height ||
                        pixels[texturePixelY * texture.width + texturePixelX].a == 0 ||
                        pixels[texturePixelY * texture.width + texturePixelX].rgba == white.rgba
                    ) {
                        continue;
                    }

                    var pointInImage = drawnMin + new Vector2((x + 0.5f) * scaleX, (y + 0.5f) * scaleY);
                    var pointInWorld = image.rectTransform.TransformPoint(pointInImage);
                    positions.Add(parent.InverseTransformPoint(pointInWorld));
                }
            }
            return positions;
        }

        /// <summary>
        /// Evaluates if the session should be complete. If the session should end,
        /// ends the provided session.
        /// </summary>
        /// <param name="session">Current minigame session.</param>
        /// <returns>True if the session was ended, false otherwise.</returns>
        private bool IsSessionComplete(CUCoreMinigameSession session) {
            if (weldingTool == null) {
                session.Cancel();
                return true;
            }
            // Cancel the minigame if the player closes the health panel.
            if (!PlayerCamera.main.woundView.activeSelf) {
                session.Cancel();
                return true;
            }
            bool fullyRepaired = weldedPlates == fillCount || limb.muscleHealth >= 99.9f || limb.dismembered;

            if (weldItem.condition <= 0.02f) {
                weldItem.condition = 0.0f;
                session.Complete();
                if (!fullyRepaired) {
                    limb.body.talker.Talk(ProstheticRepairConstants.WelderBatteryIsDead);
                }
                return true;
            }

            if (fullyRepaired) {
                session.Complete();
                return true;
            }

            return false;
        }

        /// <summary>
        /// The main update loop for the minigame.
        /// </summary>
        /// <param name="session">The current minigame session.</param>
        /// <param name="uiCasts">The UI raycast results for the update.</param>
        public override void Update(CUCoreMinigameSession session, List<RaycastResult> uiCasts) {
            if (IsSessionComplete(session)) {
                return;
            }

            var currentGrabbedItem = repairScreen.CapturedItem;

            if (currentGrabbedItem == null) {
                StopWelding();
                if (grabbedItem != null) {
                    PlacePlate(grabbedItem);
                    grabbedItem = null;
                }
            }
            else {
                if (currentGrabbedItem == weldingTool) {
                    Sprite? nextFrame = weldingEffectAnimator.GetFrame(Time.deltaTime);
                    if (nextFrame != null) {
                        weldingTool.SetSprite(weldingSparksItemID, nextFrame);
                    }
                    WeldPlate(weldingTool, Time.deltaTime);
                }
                else {
                    // Otherwise it is a plate.
                    grabbedItem = currentGrabbedItem;
                }
            }
        }

        /// <summary>
        /// Determines if the dropped plate overlaps a damage hole and creates
        /// a placed plate to be welded if so.
        /// </summary>
        /// <param name="plate">Plate that was just dropped.</param>
        private void PlacePlate(CUCoreUIItem plate) {
            var plateRect = plate.Root.GetComponent<RectTransform>();
            if (plateRect == null) {
                return;
            }

            int nearestHoleIndex = -1;
            var nearestDistance = 32.0f;
            for (int i = 0; i < holes.Count; i++) {
                var hole = holes[i];
                var holeRect = hole.Root.GetComponent<RectTransform>();
                if (holeRect == null) {
                    continue;
                }
                var distance = Vector2.Distance(plateRect.position, holeRect.position);
                if (distance < nearestDistance) {
                    nearestDistance = distance;
                    nearestHoleIndex = i;
                }
            }

            if (nearestHoleIndex == -1) {
                return;
            }

            var nearestHole = holes[nearestHoleIndex];
            plate.Root.transform.position = nearestHole.Root.transform.position;

            var placedPlateUI = repairScreen.AddProsthesisFillPlaced();
            if (placedPlateUI != null) {
                placedPlateUI.Root.transform.position = nearestHole.Root.transform.position;
                holes.RemoveAt(nearestHoleIndex);
                plates.Remove(plate);
                nearestHole.Destroy();
                plate.Destroy();
                placedPlates.Add(new(placedPlateUI));
                Sound.Play("prosthesisrepair", Vector2.zero, true, false, null, 1f, 0.7f + patchPitch, true, false);
                patchPitch += 0.05f;
            }
        }

        /// <summary>
        /// Enables the welder effects when welding begins.
        /// </summary>
        private void StartWelding() {
            weldingTool?.SetVisible(weldingSparksItemID, true);
            if (weldSource == null) {
                weldSource = CUCoreUtils.PlaySoundAt(weldClip, delay: 0.0f, volume: 1.1f);
            }
        }

        /// <summary>
        /// Disables the welder effects when welding ends.
        /// </summary>
        private void StopWelding() {
            weldingTool?.SetVisible(weldingSparksItemID, false);
#pragma warning disable IDE0031 //The null check is additionally used to verify that CUCoreUtils.PlaySoundAt was called.
            if (weldSource != null) {
                weldSource.Stop();
            }
#pragma warning restore
        }

        /// <summary>
        /// Determines if the welder is in the correct position to weld a placed plate
        /// and welds the plate if so.
        /// </summary>
        /// <param name="tool">The welding tool UI item.</param>
        /// <param name="deltaTime">The time in seconds since the last update.</param>
        private void WeldPlate(CUCoreUIItem tool, float deltaTime) {
            const float weldTimeRequired = 2.0f;
            var sparks = tool.GetObject(weldingContactItemID).GetComponent<RectTransform>();
            int currentWeldingPlateIndex = placedPlates.FindIndex(placedPlate => placedPlate.Item.Root.GetComponent<RectTransform>().Overlaps(sparks));
            if (currentWeldingPlateIndex == -1) {
                StopWelding();
                return;
            }
            StartWelding();
            var currentPlate = placedPlates[currentWeldingPlateIndex];
            currentPlate.TimeWelded += deltaTime;
            currentPlate.Item.Root.GetComponent<Image>().color = Color32.Lerp(white, orange, currentPlate.TimeWelded / weldTimeRequired);
            if (currentPlate.TimeWelded > weldTimeRequired) {
                CUCoreUtils.PlaySoundAt(weldCompleteClip, delay: 0.0f);
                currentPlate.Item.Root.GetComponent<Image>().color = blue;
                placedPlates.RemoveAt(currentWeldingPlateIndex);
                StopWelding();
                var amountToHeal = 100.0f / maxHoles;
                limb.muscleHealth = Mathf.Min(100f, limb.muscleHealth + amountToHeal);
                weldedPlates++;
                repairMaterial.condition = Mathf.Max(0.0f, repairMaterial.condition - (1.0f / maxHoles));
                weldItem.condition = Mathf.Max(0.0f, weldItem.condition - (1.0f / weldQuality));
            }
        }
    }
}
