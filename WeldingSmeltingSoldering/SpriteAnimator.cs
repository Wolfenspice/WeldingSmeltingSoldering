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
using System.Linq;
using UnityEngine;

namespace Wolfenspice.WeldingSmeltingSoldering {
    /// <summary>
    /// Animates the welding spark effect.
    /// </summary>
    public class SpriteAnimator(Sprite[] frames, float framesPerSecond, int resetFrame = 0) {

        /// <summary>
        /// The frames for animating the sprite.
        /// </summary>
        private readonly Sprite[] frames = frames;

        /// <summary>
        /// The animation rate in frames per second.
        /// </summary>
        private readonly float framesPerSecond = framesPerSecond;

        /// <summary>
        /// The frame that is considered to be the starting frame.
        /// </summary>
        private readonly int resetFrame = resetFrame;

        /// <summary>
        /// The time elapsed since the last update.
        /// </summary>
        private float elapsed = 0.0f;

        /// <summary>
        /// The index of the current frame.
        /// </summary>
        private int currentFrame = 0;

        /// <summary>
        /// Gets the frames to animate for a particular context.
        /// </summary>
        /// <param name="embeddedAssetRoot">Root folder in the assembly with the frames.</param>
        /// <param name="totalFrames">Total number of frames to load.</param>
        /// <returns>The loaded frames as a collection of sprites.</returns>
        public static Sprite[] LoadFrames(string embeddedAssetRoot, int totalFrames) {
            var frames = new Sprite[totalFrames];
            for (int i = 0; i < totalFrames; i++) {
                // Assets are <folder>/frame_001.png, <folder>/frame_002.png, etc.
                frames[i] = AssetLoader.LoadEmbeddedSprite($"{embeddedAssetRoot}.frame_{(i + 1).ToString().PadLeft(3, '0')}.png");
            }
            return frames;
        }

        /// <summary>
        /// Resets the animation to the starting frame and returns the starting frame.
        /// </summary>
        /// <returns>The starting frame.</returns>
        public Sprite Reset() {
            currentFrame = resetFrame < frames.Count() ? resetFrame : 0;
            return CurrentFrame();
        }

        /// <summary>
        /// Returns the sprite associated with the current frame. Generally used to initialize
        /// artwork with the current frame after it is created.
        /// </summary>
        /// <returns>The sprite associated with the current frame.</returns>
        public Sprite CurrentFrame() {
            return frames[currentFrame];
        }

        /// <summary>
        /// Gets the next frame of the animation that should be played.
        /// </summary>
        /// <param name="deltaTime">Time since the last update.</param>
        /// <returns>The next frame to play or null if not enough time has elapsed to play a different frame.</returns>
        public Sprite? GetFrame(float deltaTime) {
            if (frames.Length == 0 || framesPerSecond <= 0.0f) {
                return null;
            }

            float frameDuration = 1f / framesPerSecond;
            elapsed += deltaTime;
            if (elapsed < frameDuration) {
                return null;
            }

            int framesToAdvance = Mathf.FloorToInt(elapsed / frameDuration);
            elapsed -= framesToAdvance * frameDuration;
            currentFrame = (currentFrame + framesToAdvance) % frames.Length;
            return frames[currentFrame];
        }
    }
}
