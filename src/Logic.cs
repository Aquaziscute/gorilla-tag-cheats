using System;

namespace NeonPlatforms
{
    /// <summary>Decides whether powers may run. Anything unknown means no.</summary>
    public static class RoomGate
    {
        public const string ModdedPrefix = "MODDED_";

        public static bool IsAllowed(bool joinedModded, bool inRoom, string gameMode) =>
            joinedModded && inRoom && gameMode != null &&
            gameMode.IndexOf(ModdedPrefix, StringComparison.Ordinal) >= 0;
    }

    /// <summary>
    /// Multiplies a value the game may also rewrite at any time. It remembers the game's own
    /// value, so the boost never stacks on itself and can always be undone.
    /// </summary>
    public sealed class BoostedValue
    {
        private float _base, _applied;
        private bool _active;

        public float Apply(float current, float multiplier)
        {
            if (!_active || current != _applied) _base = current;
            _active = true;
            _applied = _base * multiplier;
            return _applied;
        }

        public float Restore(float current)
        {
            if (!_active) return current;
            _active = false;
            return current == _applied ? _base : current;
        }
    }

    /// <summary>True only on the frame a button goes down.</summary>
    public sealed class PressEdge
    {
        private bool _was = true; // a button already held at the start doesn't count

        public bool Pressed(bool down)
        {
            bool edge = down && !_was;
            _was = down;
            return edge;
        }

        public void Reset() => _was = true;
    }
}
