// VFXFinal · auditoría 25/12 (SH-EL-03)
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Ports;
using DaVinci.VFXFinal.View;
using global::SP.Actors;
using global::SP.Combat;
using global::SP.Presentation;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Cuerpo propio de cada enemigo caído: cuando termina de caer se hornea su pose en mallas estáticas con el material
    /// de disolución, se ocultan los renderers del soldado y se enlaza una vista SH-EL-03 sobre la copia. No toca el
    /// material ni el ragdoll del juego; al soltar (o al restaurar una partida) el soldado vuelve a verse.
    /// </summary>
    internal sealed class SpDressingCorpses : IDisposable
    {
        private const int MaxBodies = 8;
        private const float LifeSeconds = 6f;
        private const float FallSeconds = 1.4f;      // la animación de muerte del juego
        private const float RagdollSeconds = 2.6f;   // lanzado por una explosión: hasta que se asienta

        private sealed class Body
        {
            public GameObject Root;
            public GameObject View;
            public float BornAt;
            public readonly List<Mesh> Meshes = new List<Mesh>(4);
        }

        private struct Falling
        {
            public EntityId Id;
            public float At;
        }

        private readonly List<Falling> _falling = new List<Falling>(MaxBodies);
        private readonly List<Body> _bodies = new List<Body>(MaxBodies);
        private readonly List<Renderer> _hidden = new List<Renderer>(32);
        private readonly List<ISubscription> _subscriptions = new List<ISubscription>(2);
        private readonly ViewScope _views;
        private readonly IClock _clock;
        private readonly Material _material;
        private readonly GameObject _viewPrefab;

        public SpDressingCorpses(IDomainBus domain, ViewScope views, IClock clock, Material material, GameObject viewPrefab)
        {
            _views = views;
            _clock = clock;
            _material = material;
            _viewPrefab = viewPrefab;
            _subscriptions.Add(domain.Subscribe<SoldierStateChanged>(OnSoldierState));
            _subscriptions.Add(domain.Subscribe<WorldResyncRequested>(OnResync));
        }

        public void Sample(float now)
        {
            for (int i = _falling.Count - 1; i >= 0; i--)
            {
                Falling falling = _falling[i];
                if (now >= falling.At)
                {
                    _falling.RemoveAt(i);
                    Settle(falling.Id);
                }
            }

            for (int i = _bodies.Count - 1; i >= 0; i--)
            {
                if (now - _bodies[i].BornAt >= LifeSeconds)
                {
                    Release(_bodies[i]);
                    _bodies.RemoveAt(i);
                }
            }
        }

        public void Dispose()
        {
            for (int i = 0; i < _subscriptions.Count; i++)
            {
                _subscriptions[i].Dispose();
            }

            _subscriptions.Clear();
            RestoreAll();
        }

        private void OnResync(in WorldResyncRequested request)
        {
            RestoreAll();
        }

        private void RestoreAll()
        {
            _falling.Clear();
            for (int i = 0; i < _bodies.Count; i++)
            {
                Release(_bodies[i]);
            }

            _bodies.Clear();
            for (int i = 0; i < _hidden.Count; i++)
            {
                if (_hidden[i] != null)
                {
                    _hidden[i].enabled = true;
                }
            }

            _hidden.Clear();
        }

        private void OnSoldierState(in SoldierStateChanged fact)
        {
            if (fact.State != SoldierState.Dead || fact.Id.Value <= 0 || _material == null || _viewPrefab == null
                || _views == null || !_views.IsBound)
            {
                return;
            }

            Soldier soldier = SpActors.Find(fact.Id.Value);
            if (soldier == null || soldier.Team != TeamId.Enemy)
            {
                return;
            }

            var ragdoll = soldier.GetComponent<RagdollDeExplosion>();
            float wait = ragdoll != null && ragdoll.Activo ? RagdollSeconds : FallSeconds;
            _falling.Add(new Falling { Id = fact.Id, At = _clock.Time + wait });
        }

        private void Settle(EntityId id)
        {
            Soldier soldier = _bodies.Count < MaxBodies && _views != null && _views.IsBound ? SpActors.Find(id.Value) : null;
            if (soldier == null || soldier.Health == null || soldier.Health.IsAlive)
            {
                return;
            }

            var body = new Body { Root = new GameObject("VFXF_Caido"), BornAt = _clock.Time };
            body.Root.transform.position = soldier.transform.position;
            foreach (SkinnedMeshRenderer skin in soldier.GetComponentsInChildren<SkinnedMeshRenderer>(false))
            {
                if (!skin.enabled || skin.sharedMesh == null)
                {
                    continue;
                }

                Copy(skin, body);
                skin.enabled = false;
                _hidden.Add(skin);
            }

            if (body.Meshes.Count == 0)
            {
                Object.Destroy(body.Root);
                return;
            }

            body.Root.AddComponent<EntityLink>().Assign(id);
            body.View = Object.Instantiate(_viewPrefab, _views.transform, false);
            body.View.name = "VFXF_" + _viewPrefab.name + "_Caido";
            ITargetedView targeted = body.View.GetComponent<ITargetedView>();
            if (targeted != null)
            {
                targeted.AddTarget(body.Root);
                _views.BindSpawned(body.View);
            }

            _bodies.Add(body);
        }

        private void Copy(SkinnedMeshRenderer skin, Body body)
        {
            var mesh = new Mesh { name = "VFXF_Pose" };
            skin.BakeMesh(mesh, true);
            body.Meshes.Add(mesh);
            var piece = new GameObject(skin.name);
            piece.transform.SetParent(body.Root.transform, false);
            piece.transform.SetPositionAndRotation(skin.transform.position, skin.transform.rotation);
            piece.AddComponent<MeshFilter>().sharedMesh = mesh;
            var materials = new Material[Mathf.Max(1, mesh.subMeshCount)];
            for (int i = 0; i < materials.Length; i++)
            {
                materials[i] = _material;
            }

            piece.AddComponent<MeshRenderer>().sharedMaterials = materials;
        }

        private static void Release(Body body)
        {
            if (body.View != null)
            {
                Object.Destroy(body.View);
            }

            if (body.Root != null)
            {
                Object.Destroy(body.Root);
            }

            for (int i = 0; i < body.Meshes.Count; i++)
            {
                Object.Destroy(body.Meshes[i]);
            }
        }
    }
}
