using CUCoreLib.Networking;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Wolfenspice.WeldingSmeltingSoldering {
    /// <summary>
    /// Utilities for interacting with the multiplayer mod and multiplayer API.
    /// </summary>
    public static class MultiplayerUtilities {
        /// <summary>
        /// Gets the current list of connected client IDs.
        /// </summary>
        /// <param name="clientIds">The client IDs if the list could be read.</param>
        /// <returns>True if the IDs were read successfully; otherwise, false.</returns>
        public static bool TryGetConnectedClientIds(out IReadOnlyList<ushort> clientIds) {
            clientIds = Array.Empty<ushort>();

            var serverMainType = MultiplayerApi.ResolveKrokMpType("ServerMain");
            if (serverMainType == null) {
                Logger.LogWarning("Could not find the multiplayer ServerMain type.");
                return false;
            }

            var member = MultiplayerApi.FindKrokMpMember(serverMainType, "AllClientIds");
            if (member == null) {
                Logger.LogWarning("Could not find ServerMain.AllClientIds in the multiplayer mod.");
                return false;
            }

            // Guys, you're killin me. I know this is hobby code, but come on.
            // The following abuse of reflection is to read the list of connected clients.
            // This could be avoided if CUCoreLib would provide a read-only property exposing this field.
            // Not only is reflection required here, reflection is required in CUCoreLib when it interacts
            // with the multiplayer mod. This is horrific for performance.
            try {
                object? value;
                switch (member) {
                    case FieldInfo field when field.IsStatic:
                        value = field.GetValue(null);
                        break;
                    case PropertyInfo property when property.GetIndexParameters().Length == 0 && (property.GetMethod?.IsStatic ?? false):
                        value = property.GetValue(null);
                        break;
                    default:
                        Logger.LogWarning("ServerMain.AllClientIds is not a readable static field or property.");
                        return false;
                }

                if (!(value is IEnumerable knetids)) {
                    Logger.LogWarning("ServerMain.AllClientIds did not contain an enumerable client ID list.");
                    return false;
                }

                var result = new List<ushort>();
                // Why. Why a custom structure that only wraps a primitive.
                foreach (var knetid in knetids) {
                    if (knetid != null) {
                        var knetIdType = knetid.GetType();
                        var idField = knetIdType.GetField("id", BindingFlags.Instance | BindingFlags.Public);
                        var idProperty = knetIdType.GetProperty("id", BindingFlags.Instance | BindingFlags.Public);
                        object? id;

                        if (idField != null) {
                            id = idField.GetValue(knetid);
                        }
                        else if (idProperty != null && idProperty.GetIndexParameters().Length == 0 && idProperty.GetGetMethod(true)?.IsStatic == false) {
                            id = idProperty.GetValue(knetid);
                        }
                        else {
                            Logger.LogWarning($"Could not find a readable instance id field or property on {knetIdType.FullName}.");
                            return false;
                        }

                        result.Add(Convert.ToUInt16(id));
                    }
                }

                clientIds = result;
                return true;
            }
            catch (Exception ex) {
                Logger.LogWarning($"Failed to read ServerMain.AllClientIds: {ex}");
                return false;
            }
        }

        /// <summary>
        /// Determines if any player is close to the location.
        /// </summary>
        /// <param name="position">The position to inspect.</param>
        /// <param name="distance">The distance from the position.</param>
        /// <returns></returns>
        public static bool IsAnyPlayerWithin(Vector3 position, float distance) {
            if (MultiplayerApi.IsAvailable && TryGetConnectedClientIds(out var clientIds) && clientIds.Count > 0) {
                // TODO: It is pure agony to acquire the player positions
                // based on the current library API's. I'm not sure why we publish
                // open source code like this.
                // For now, multiplayer won't filter player distances from the provided
                // position.
                return true;
            }
            else {
                var body = PlayerCamera.main.body.transform.position;
                return Vector3.Distance(body, position) <= distance;
            }
        }
    }
}
