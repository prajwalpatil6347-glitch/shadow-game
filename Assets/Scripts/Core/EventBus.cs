using System;
using System.Collections.Generic;

namespace ShadowEscape.Core
{
    /// <summary>
    /// Event bus for decoupled communication between systems.
    /// </summary>
    public static class EventBus
    {
        private static readonly Dictionary<Type, Delegate> _events = new Dictionary<Type, Delegate>();

        public static void Subscribe<T>(Action<T> onEvent)
        {
            var type = typeof(T);
            if (_events.ContainsKey(type))
            {
                _events[type] = Delegate.Combine(_events[type], onEvent);
            }
            else
            {
                _events[type] = onEvent;
            }
        }

        public static void Unsubscribe<T>(Action<T> onEvent)
        {
            var type = typeof(T);
            if (_events.ContainsKey(type))
            {
                _events[type] = Delegate.Remove(_events[type], onEvent);
                if (_events[type] == null)
                {
                    _events.Remove(type);
                }
            }
        }

        public static void Publish<T>(T eventData)
        {
            var type = typeof(T);
            if (_events.ContainsKey(type))
            {
                var action = _events[type] as Action<T>;
                action?.Invoke(eventData);
            }
        }
    }

    // Common Events
    public struct GameStateChangedEvent { public GameState NewState; }
    public struct PlayerDiedEvent { }
    public struct PlayerHealthChangedEvent { public float CurrentHealth; public float MaxHealth; }
}
