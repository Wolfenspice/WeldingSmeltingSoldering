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
using CUCoreLib.Networking;
using CUCoreLib.Registries;
using System.Collections.Generic;
using UnityEngine;
using Wolfenspice.WeldingSmeltingSoldering.Locale;

namespace Wolfenspice.WeldingSmeltingSoldering.Items.Components {

    /// <summary>
    /// Defines the component for the thermite burning effect.
    /// </summary>
    public sealed class ThermiteBurnComponent : MonoBehaviour {

        /// <summary>
        /// Localization string for warning that the thermite can cause blindness.
        /// </summary>
        private static readonly string WarnBlindness = LocaleRegistry.Get(LocaleConstants.Other, "warnblindness", "Ahh! My eyes!");

        /// <summary>
        /// The item for this component.
        /// </summary>
        private Item? item = null;

        /// <summary>
        /// The sprite renderer for the item.
        /// </summary>
        private SpriteRenderer? itemRenderer;

        /// <summary>
        /// The sprite renderer for the effect.
        /// </summary>
        private SpriteRenderer? effectRenderer;

        /// <summary>
        /// The fire component for the effect.
        /// </summary>
        FireComponent? fireComponent;

        /// <summary>
        /// Amount of times per second that damage is applied to nearby blocks and buildings.
        /// </summary>
        private const float damageTickTime = 0.25f;

        /// <summary>
        /// Damage applied to nearby blocks per tick.
        /// </summary>
        private float damagePerTick;

        /// <summary>
        /// Lifetime of the burning thermite before it is destroyed.
        /// Its condition degrades over this time span.
        /// </summary>
        private float lifetime;

        /// <summary>
        /// The sparking/burning effect scales over a short period from
        /// 0.0f to this value.
        /// </summary>
        private const float maxSpriteScale = 1.5f;

        /// <summary>
        /// Maximum intensity of the light.
        /// </summary>
        public float maxLightIntensity = 1.0f;

        /// <summary>
        /// The time over which the sprite effect scales.
        /// </summary>
        private const float effectScaleTime = 3.0f;

        /// <summary>
        /// The initial time during which no damage is applied.
        /// </summary>
        private const float damageStartupTime = 2.0f;

        /// <summary>
        /// Timer used to track total lifetime.
        /// </summary>
        private float timeElapsed = 0.0f;

        /// <summary>
        /// Timer used to track how long the player has been exposed to
        /// the dangerous brightness of the burning thermite.
        /// </summary>
        private float blindnessTime = 0.0f;

        /// <summary>
        /// Tracks if the player has vocalized about eye damage.
        /// </summary>
        private bool warnedBlindness = false;

        /// <summary>
        /// Timer used to track when damage is applied.
        /// </summary>
        private float damageTimer = 0.0f;

        /// <summary>
        /// Reference to the <see cref="WorldGeneration"/> singleton.
        /// </summary>
        private readonly WorldGeneration world = WorldGeneration.world;

        /// <summary>
        /// Called when the object is instantiated.
        /// </summary>
        public void Awake() {
            item = GetComponent<Item>();
            itemRenderer = GetComponent<SpriteRenderer>();
            effectRenderer = GetComponent<SpriteAnimatorComponent>()?.renderer;
            fireComponent = GetComponent<FireComponent>();
            damagePerTick = ItemRegistry.GetCustomData(item, "damagePerTick", 10.0f);
            lifetime = ItemRegistry.GetCustomData(item, "lifetime", 30.0f);
            maxLightIntensity = ItemRegistry.GetCustomData(item, "lightIntensity", 1.0f);
        }

        /// <summary>
        /// Returns the blocks that are eligible to be damaged by the thermite.
        /// </summary>
        /// <returns>Block positions of blocks eligible to be damaged.</returns>
        private List<Vector2Int> GetBlocksBeneath() {
            Vector2Int center = world.WorldToBlockPos(transform.position);
            List<Vector2Int> blocksBeneath = [];
            for (int x = -1; x <= 1; x++) {
                for (int y = 0; y >= -2; y--) {
                    Vector2Int newBlockPosition = center + new Vector2Int(x, y);
                    if (world.GetBlock(newBlockPosition) == 0) {
                        continue;
                    }
                    blocksBeneath.Add(newBlockPosition);
                    break;
                }
            }

            return blocksBeneath;
        }

        /// <summary>
        /// Sets the scaling of the effect sprite and shifts it down such that it is aligned with the powder icon.
        /// </summary>
        /// <param name="spriteScale">Scale to set.</param>
        private void SetSpriteScale(float spriteScale) {
            if (itemRenderer == null || effectRenderer == null) {
                return;
            }
            effectRenderer.transform.localScale = new Vector2(spriteScale, spriteScale);
            float horizontalOffset = 0.1f * spriteScale;
            float verticalOffset = effectRenderer.sprite.bounds.extents.y * spriteScale;
            var itemRendererBottom = itemRenderer.transform.position.y - itemRenderer.sprite.bounds.extents.y;
            effectRenderer.transform.position = new(
                itemRenderer.transform.position.x - horizontalOffset,
                itemRendererBottom + verticalOffset
            );
        }

        /// <summary>
        /// Scales the spark effect over time.
        /// </summary>
        private void ScaleSparkEffect() {
            if (item == null || effectRenderer == null || fireComponent == null) {
                return;
            }
            if (timeElapsed < (lifetime - (effectScaleTime * 2.0f))) {
                float scalingFactor = timeElapsed / effectScaleTime;
                SetSpriteScale(Mathf.Lerp(0.0f, maxSpriteScale, scalingFactor));
                fireComponent.light?.intensity = Mathf.Lerp(0.0f, maxLightIntensity, scalingFactor);
            }
            else if (timeElapsed < lifetime) {
                float scalingFactor = 1.0f / (lifetime - timeElapsed);
                SetSpriteScale(Mathf.Lerp(maxSpriteScale, 0.0f, scalingFactor));
                fireComponent.light?.intensity = Mathf.Lerp(0.0f, maxLightIntensity, scalingFactor);
            }
            else {
                SetSpriteScale(0.0f);
            }

        }

        /// <summary>
        /// Degrades the item's condition based on its lifetime and the total time elapsed.
        /// </summary>
        private void DegradeItemCondition() {
            if (item == null) {
                return;
            }
            if (item.isWet) {
                item.condition = 0.0f;
            }
            else {
                item.condition = Mathf.Lerp(1.0f, 0.0f, timeElapsed / lifetime);
            }
        }

        /// <summary>
        /// Indicates if the damage from the thermite is active.
        /// </summary>
        /// <returns>True if the damage is active, false otherwise.</returns>
        private bool IsDamageActive() => timeElapsed > damageStartupTime && timeElapsed < (lifetime - damageStartupTime);

        /// <summary>
        /// Evaluates and potentially applies damage to blocks affected by the thermite.
        /// </summary>
        private void EvaluateBlockDamage() {
            if (!IsDamageActive()) {
                return;
            }
            damageTimer += Time.deltaTime;
            if (damageTimer > damageTickTime) {
                damageTimer = 0.0f;

                // Damage blocks beneath and directly to the left and right of the block beneath
                foreach (var blockPosition in GetBlocksBeneath()) {
                    world.DamageBlock(blockPosition, damagePerTick, true, true, true);
                }
            }
        }

        /// <summary>
        /// Applies burning damage to the player.
        /// </summary>
        /// <param name="body">The player's body.</param>
        private static void ApplyBurningDamage(Body body) {
            body.Scream();
            if (body.consciousness < 50f && !body.inCardiacArrest) {
                body.eyePanicTime = 0.2f;
                body.adrenaline = Mathf.Max(body.adrenaline, 10f);
                body.consciousness += Time.fixedDeltaTime * 10f;
            }
            if (body.shock > 0f) {
                body.shock -= Time.fixedDeltaTime * 4f;
            }
            foreach (var limb in body.limbs) {
                float armorReduction = limb.GetArmorReduction();
                limb.DamageWearables(Time.fixedDeltaTime * 0.02f);
                limb.pain += (Time.fixedDeltaTime * 2.0f) / armorReduction;
                limb.skinHealth -= (Time.fixedDeltaTime * 3.0f) / armorReduction;
                limb.muscleHealth -= (Time.fixedDeltaTime * 2.0f) / armorReduction;
                limb.bleedAmount -= 1.0f * Time.fixedDeltaTime;
            }
        }

        /// <summary>
        /// Determines if the player is protected from blindness.
        /// </summary>
        /// <param name="body">The player's body.</param>
        /// <returns>True if the player is protected from blindness, false otherwise.</returns>
        private bool IsProtectedFromBlindness(Body body) {
            float dx = transform.position.x - body.transform.position.x;
            bool isFacingTowardSource = body.isRight ? dx >= 0f : dx <= 0f;
            return
                body.bothEyesGone ||
                body.HasWearable("safetyglasses") ||
                body.HasWearable("autozoomgoggles") ||
                body.HasWearable("welding_goggles") ||
                body.HasWearable("blindfold") ||
                body.limbs[0].GetComponent("ProstheticEye") != null ||
                !isFacingTowardSource;
        }

        /// <summary>
        /// Evaluates if blindness should be applied and applies it if so.
        /// </summary>
        /// <param name="body">The player's body.</param>
        /// <returns>True if the conditions to apply blindness were satisfied, false otherwise.</returns>
        private bool AppliedBlindness(Body body) {
            const float blindnessExposureTime = 6.0f;
            if (IsProtectedFromBlindness(body)) {
                return false;
            }
            if (!warnedBlindness) {
                warnedBlindness = true;
                body.talker.Talk(WarnBlindness);
            }
            else {
                body.Scream();
            }
            body.limbs[0].pain += Time.fixedDeltaTime;
            if (blindnessTime > blindnessExposureTime) {
                if (!body.eyeGone) {
                    blindnessTime = 0.0f;
                    body.Scream();
                    body.eyeGone = true;
                    body.limbs[0].pain = 50f;
                    body.traumaAmount += 15f;
                }
                else if (!body.bothEyesGone) {
                    body.Scream();
                    body.bothEyesGone = true;
                    body.limbs[0].pain = 50f;
                    body.traumaAmount += 15f;
                }
            }
            return true;
        }

        /// <summary>
        /// Applies burning and blindness effects to the local player when the damage source is active and within range.
        /// </summary>
        /// <remarks>Updates the blindness duration based on whether the blindness effect is currently
        /// applied.</remarks>
        private void ApplyPlayerDamage() {
            if (!IsDamageActive()) {
                return;
            }
            if (MultiplayerApi.TryGetLocalBody(out var body)) {
                float distance = (transform.position - body.transform.position).sqrMagnitude;
                const float burnRange = 30.0f;
                if (distance < burnRange) {
                    ApplyBurningDamage(body);
                }
                const float blindnessRange = 80.0f;
                if (distance < blindnessRange) {
                    if (AppliedBlindness(body)) {
                        blindnessTime += Time.deltaTime;
                    }
                    else {
                        blindnessTime = Mathf.Max(0.0f, blindnessTime - Time.deltaTime);
                    }
                }
            }
        }

        /// <summary>
        /// Called as part of the main update loop.
        /// </summary>
        public void Update() {
            // Keep the item upright
            item?.transform.rotation = Quaternion.identity;
            timeElapsed += Time.deltaTime;
            ScaleSparkEffect();
            EvaluateBlockDamage();
            DegradeItemCondition();
            ApplyPlayerDamage();
        }

        /// <summary>
        /// Called when the object is destroyed.
        /// </summary>
        public void OnDestroy() {
            if (item != null) {
                CustomInstantiate.InstantiateReturn("scrapmetal", item.transform.position, Quaternion.identity, Random.Range(0.05f, 0.15f));
            }
        }
    }
}
