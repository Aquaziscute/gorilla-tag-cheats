using System;
using BepInEx;
using BepInEx.Configuration;
using GorillaLibrary;
using GorillaLibrary.Attributes;
using GorillaLocomotion;
using HarmonyLib;

namespace NeonPlatforms
{
    [BepInPlugin(Id, "Neon Platforms", "1.0.0")]
    [BepInDependency("dev.gorillalibrary", "1.1.0")]
    [ModdedGamemode]
    public class Plugin : GorillaUnityPlugin
    {
        public const string Id = "neonplatforms.gorillatag";

        private static Plugin _instance;

        private readonly Platform _left = new Platform(true);
        private readonly Platform _right = new Platform(false);
        private readonly PressEdge _boostButton = new PressEdge();

        private ConfigEntry<float> _size, _boost;
        private bool _joinedModded, _failed;

        private void Awake()
        {
            _instance = this;
            _size = Config.Bind("Platforms", "Size", 0.35f, new ConfigDescription(
                "Platform width in metres.", new AcceptableValueRange<float>(0.15f, 1f)));
            _boost = Config.Bind("Speed", "Multiplier", 1.4f, new ConfigDescription(
                "How much faster the speed boost makes you.", new AcceptableValueRange<float>(1f, 2f)));
            new Harmony(Id).PatchAll(typeof(PlayerMovePatch));
        }

        [ModdedGamemodeJoin]
        private void OnModdedJoin() { _joinedModded = true; Logger.LogInfo("Modded room: powers unlocked."); }

        [ModdedGamemodeLeave]
        private void OnModdedLeave() { _joinedModded = false; StopAll(); }

        public override void OnDisable() => StopAll();

        private bool Allowed()
        {
            NetworkSystem net = NetworkSystem.Instance;
            return !_failed && enabled && net != null &&
                   RoomGate.IsAllowed(_joinedModded, net.InRoom, net.GameModeString);
        }

        internal static void EnforceGate()
        {
            if (_instance == null || !_instance.Allowed()) SpeedBoost.On = false;
        }

        private void Update()
        {
            if (!Allowed()) { StopAll(); return; }
            ControllerInputPoller input = ControllerInputPoller.instance;
            if (input == null || GTPlayer.Instance == null || GorillaTagger.Instance == null) return;

            try
            {
                _left.Tick(input.leftControllerGripFloat > 0.5f, _size.Value);
                _right.Tick(input.rightControllerGripFloat > 0.5f, _size.Value);

                SpeedBoost.Multiplier = _boost.Value;
                if (_boostButton.Pressed(input.leftControllerSecondaryButton))
                {
                    SpeedBoost.On = !SpeedBoost.On;
                    GorillaTagger.Instance.StartVibration(true, SpeedBoost.On ? 0.8f : 0.25f, SpeedBoost.On ? 0.25f : 0.08f);
                    Logger.LogInfo("Speed boost " + (SpeedBoost.On ? "on" : "off"));
                }
            }
            catch (Exception ex)
            {
                _failed = true; // stay off until restart instead of erroring every frame
                StopAll();
                Logger.LogError("Neon Platforms turned itself off after an error: " + ex);
            }
        }

        private void StopAll()
        {
            SpeedBoost.On = false;
            _boostButton.Reset();
            _left.Remove();
            _right.Remove();
        }
    }
}
