using GorillaLocomotion;
using UnityEngine;

namespace NeonPlatforms
{
    /// <summary>One hand's platform. Only you can see or stand on it.</summary>
    internal sealed class Platform
    {
        private const float DropBelowHand = 0.07f; // clears the hand so it isn't spawned inside it
        private const float Thickness = 0.03f;

        private readonly bool _left;
        private GameObject _object;
        private Material _material;

        public Platform(bool left) => _left = left;

        public void Tick(bool gripped, float size)
        {
            if (!gripped) { Remove(); return; }
            if (_object == null) Spawn(size);
            if (_material != null)
                _material.color = Color.HSVToRGB(Mathf.Repeat(Time.time * 0.25f + (_left ? 0f : 0.5f), 1f), 0.85f, 1f);
        }

        private void Spawn(float size)
        {
            GTPlayer player = GTPlayer.Instance;
            float scale = player.scale;

            _object = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _object.name = "NeonPlatform";
            _object.layer = PickLayer(player.locomotionEnabledLayers);
            _object.transform.localScale = new Vector3(size, Thickness, size) * scale;
            _object.transform.SetPositionAndRotation(
                player.GetHandPosition(_left, StiltID.None) + Vector3.down * ((DropBelowHand + Thickness / 2f) * scale),
                Quaternion.Euler(0f, player.headCollider.transform.eulerAngles.y, 0f));
            _object.AddComponent<GorillaSurfaceOverride>();

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("GUI/Text Shader");
            Renderer renderer = _object.GetComponent<Renderer>();
            if (shader != null) renderer.sharedMaterial = _material = new Material(shader);
            else _material = renderer.material;

            GorillaTagger.Instance.StartVibration(_left, 0.3f, 0.04f);
        }

        // Hands only collide with layers in the game's locomotion mask.
        private static int PickLayer(LayerMask mask)
        {
            if ((mask.value & 1) != 0) return 0;
            for (int i = 1; i < 32; i++)
                if ((mask.value & (1 << i)) != 0) return i;
            return 0;
        }

        public void Remove()
        {
            if (_object != null) Object.Destroy(_object);
            if (_material != null) Object.Destroy(_material);
            _object = null;
            _material = null;
        }
    }
}
