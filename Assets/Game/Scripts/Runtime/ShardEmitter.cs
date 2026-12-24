using System.Collections.Generic;
using UnityEngine;

namespace BlockJam
{
    /// <summary>Throws small bricks around where a block breaks.</summary>
    public sealed class ShardEmitter : MonoBehaviour
    {
        private const int ShardsPerCell = 14;
        private const float SpreadSpeed = 6f;
        private const float MinPushSpeed = 0.5f;
        private const float MaxPushSpeed = 3f;
        private const float MinUpSpeed = 3f;
        private const float MaxUpSpeed = 6.5f;
        private const float SpinSpeed = 9f;
        private const float Gravity = 16f;

        // One for each colour, because all particles of a system share its material.
        private readonly Dictionary<Material, ParticleSystem> _systems = new Dictionary<Material, ParticleSystem>();
        private Mesh _mesh;

        /// <summary>Breaks one cell of a block.</summary>
        /// <param name="center">Middle of the cell, relative to this object.</param>
        /// <param name="push">The direction the shards are pushed in, or zero to throw them all around.</param>
        public void Break(Vector3 center, Vector3 push, Material material)
        {
            var system = GetSystem(material);
            for (var i = 0; i < ShardsPerCell; i++)
            {
                var offset = new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(-0.2f, 0.1f), Random.Range(-0.4f, 0.4f));
                var velocity = offset * SpreadSpeed + push * Random.Range(MinPushSpeed, MaxPushSpeed);
                velocity.y = Random.Range(MinUpSpeed, MaxUpSpeed);
                system.Emit(new ParticleSystem.EmitParams { position = center + offset, velocity = velocity }, 1);
            }
        }

        private void Awake() => _mesh = CreateMesh();

        private void OnDestroy() => Destroy(_mesh);

        private ParticleSystem GetSystem(Material material)
        {
            if (!_systems.TryGetValue(material, out var system))
                _systems[material] = system = CreateSystem(material);
            return system;
        }

        private ParticleSystem CreateSystem(Material material)
        {
            var system = new GameObject(material.name).AddComponent<ParticleSystem>();
            system.transform.SetParent(transform, false);

            // Only Break makes particles.
            var emission = system.emission;
            emission.enabled = false;

            var main = system.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.85f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.14f, 0.36f);
            main.startRotation3D = true;
            main.startRotationX = main.startRotationY = main.startRotationZ = new ParticleSystem.MinMaxCurve(-Mathf.PI, Mathf.PI);

            var gravity = system.forceOverLifetime;
            gravity.enabled = true;
            gravity.y = -Gravity;

            var spin = system.rotationOverLifetime;
            spin.enabled = true;
            spin.separateAxes = true;
            spin.x = spin.y = spin.z = new ParticleSystem.MinMaxCurve(-SpinSpeed, SpinSpeed);

            var size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
                new Keyframe(0f, 1f, 0f, 0f), new Keyframe(0.5f, 1f, 0f, 0f), new Keyframe(1f, 0f, -3f, 0f)));

            var view = system.GetComponent<ParticleSystemRenderer>();
            view.renderMode = ParticleSystemRenderMode.Mesh;
            view.alignment = ParticleSystemRenderSpace.Local;
            view.enableGPUInstancing = false;
            view.mesh = _mesh;
            view.sharedMaterial = material;
            return system;
        }

        // A brick with a single stud, one unit wide.
        private static Mesh CreateMesh()
        {
            const float half = 0.5f;
            const float height = 0.35f;
            var body = Outline.Rectangle(new Rect(-half, -half, 2f * half, 2f * half), 0.16f);
            var builder = new SolidMeshBuilder();
            builder.AddSolid(body, -height, height, 0.1f);
            builder.AddUnderside(body, -height);
            builder.AddSolid(Outline.Circle(Vector2.zero, 0.3f), height, height + 0.18f, 0.08f);
            return builder.ToMesh("Shard", true);
        }
    }
}
