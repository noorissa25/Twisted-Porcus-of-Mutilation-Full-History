using System;
using System.Collections.Generic;
using UnityEngine;

// Yash's edit for the git exercise

namespace MagiciansForHire.Systems
{
    // A sound that something made in the world, and how far the sound is carried
    public readonly struct NoiseEvent
    {
        public readonly Vector3 Position;
        // Radius in meters. Listeners that are within this range react. (This time their own hearing multiplier)
        public readonly float Radius;
        // Who made the sound (a player, an object in the world, etc. Can be null)
        public readonly GameObject Source;

        public NoiseEvent(Vector3 position, float radius, GameObject source)
        {
            Position = position;
            Radius = radius;
            Source = source;
        }
    }

    // Interface for anything that reacts to noises (like monsters)
    public interface INoiseListener
    {
        void OnNoiseHeard(NoiseEvent noise);
    }

    // This is a global sound/noise system that is used by a monsters AI
    // Anything in the game can create a noise by calling NoiseSystem.Emit()
    // For example if a character walks on broken glass, fires a weapon, knocks something over, etc.
    // Enemies or other objects that want to hear noises need to register as INoiseListener objects.
    // When a noise is made, every listener that is registered is notified. Each listener then decides 
    // if the noise was close enough to hear
    public static class NoiseSystem
    {
        // List of all objects that are currently listening for noises
        private static readonly List<INoiseListener> Listeners = new List<INoiseListener>();

        // event that fires whenever any noise is created
        public static event Action<NoiseEvent> NoiseEmitted;

        // Adds an object to the list of noise listeners
        public static void Register(INoiseListener listener)
        {
            // Make sure the listener exists and is not already registered
            if (listener != null && !Listeners.Contains(listener))
            {
                Listeners.Add(listener);
            }
        }

        // Removes an object from the list of noise listeners
        public static void Unregister(INoiseListener listener)
        {
            Listeners.Remove(listener);
        }

        // Emit creates a noise at a certain position with a certain hearing radius
        // position: where the noise happened
        // radius: how far the noise can be heard
        // source: the GameObject that caused the noise
        // source = null by default, in case we just want to emit a noise somewhere
        public static void Emit(Vector3 position, float radius, GameObject source = null)
        {
            // If a noise has no range, it can't be sent anywhere
            if (radius <= 0f)
            {
                return;
            }

            // Store all the information about the noise in a NoiseEvent
            var noise = new NoiseEvent(position, radius, source);
            
            // If anything is subscribed to the NoiseEmitted event, notify them.
            if (NoiseEmitted != null)
            {
                NoiseEmitted.Invoke(noise);
            }

            // Go through all registered noise listeners.
            // We are iterating backwards to support an edge case where a listener may remove itself
            // from the list while reacting to the noise
            for (int i = Listeners.Count - 1; i >= 0; i--)
            {
                if (i >= Listeners.Count)
                {
                    continue;
                }

                // If this listener was a unity object athat has been destroyed then remove it from the list
                INoiseListener listener = Listeners[i];
                if (listener is UnityEngine.Object unityObject && unityObject == null)
                {
                    Listeners.RemoveAt(i); // destroyed without unregistering
                    continue;
                }

                // Tell this listener that a noise happened
                listener.OnNoiseHeard(noise);
            }
        }

        // Yash: This fixed a bug where static variables were being reset
        // makes sure that the listener list and event are always reset
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Listeners.Clear();
            NoiseEmitted = null;
        }
    }
}
