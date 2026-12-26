// VFXFinal · WP-14 · contrato v1
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Escribe propiedades de un renderer por <see cref="MaterialPropertyBlock"/>, conviviendo con otras vistas que
    /// escriben el mismo renderer (plan, 6.1, regla 5). Nunca toca el material compartido ni crea instancias.
    /// <list type="bullet">
    /// <item><c>Set*</c> sólo anota el valor; <see cref="Apply"/> lo escribe: <c>GetPropertyBlock</c> (trae lo que
    /// pusieron los demás) -> escribe TODAS las propiedades de este driver -> <c>SetPropertyBlock</c>. Si no hay nada
    /// pendiente, Apply no hace nada.</item>
    /// <item><see cref="Clear"/> quita sólo lo de este driver: reconstruye el bloque copiando lo que tiene de las
    /// propiedades declaradas en los shaders del renderer, salvo las suyas. Si no queda nada, quita el bloque (el
    /// renderer vuelve al SRP Batcher). Límite: un valor que otro driver haya puesto en una propiedad NO declarada en el
    /// shader (un global no expuesto) se pierde; ese driver lo repone en su próximo Apply.</item>
    /// <item>Si el renderer fue destruido, todo es un no-op.</item>
    /// </list>
    /// Uso típico: crear uno por renderer en <c>OnBind</c>, <c>Set*</c> + <c>Apply</c> al animar, <c>Clear</c> en
    /// <c>OnReset</c>/<c>OnUnbind</c>. Ids con <c>Shader.PropertyToID</c> en campos <c>static readonly int</c>.
    /// </summary>
    public sealed class MaterialDriver
    {
        private readonly Renderer _renderer;
        private readonly List<Property> _owned = new List<Property>();
        private readonly List<Material> _materials = new List<Material>();
        private MaterialPropertyBlock _block;
        private MaterialPropertyBlock _rebuilt;
        private bool _dirty;

        public MaterialDriver(Renderer renderer)
        {
            _renderer = renderer != null ? renderer : throw new ArgumentNullException(nameof(renderer));
        }

        /// <summary>El renderer que maneja.</summary>
        public Renderer Renderer => _renderer;

        /// <summary>Propiedades que este driver escribió (o tiene anotadas) y no limpió.</summary>
        public int PropertyCount => _owned.Count;

        /// <summary>true si hay valores anotados que todavía no se escribieron.</summary>
        public bool HasPending => _dirty;

        public void SetFloat(int propertyId, float value)
        {
            Store(propertyId, Kind.Float, new Vector4(value, 0f, 0f, 0f));
        }

        public void SetVector(int propertyId, Vector4 value)
        {
            Store(propertyId, Kind.Vector, value);
        }

        public void SetColor(int propertyId, Color value)
        {
            Store(propertyId, Kind.Color, new Vector4(value.r, value.g, value.b, value.a));
        }

        /// <summary>true si este driver tiene esa propiedad (escrita o pendiente).</summary>
        public bool Owns(int propertyId)
        {
            return IndexOf(propertyId) >= 0;
        }

        /// <summary>GetPropertyBlock -> escribe lo de este driver -> SetPropertyBlock. Sin pendientes no hace nada.</summary>
        public void Apply()
        {
            if (!_dirty || _renderer == null)
            {
                return;
            }

            MaterialPropertyBlock block = Block();
            _renderer.GetPropertyBlock(block);
            for (int i = 0; i < _owned.Count; i++)
            {
                Write(block, _owned[i]);
            }

            _renderer.SetPropertyBlock(block);
            _dirty = false;
        }

        /// <summary>Quita del renderer sólo las propiedades de este driver y las olvida.</summary>
        public void Clear()
        {
            if (_owned.Count == 0)
            {
                _dirty = false;
                return;
            }

            if (_renderer != null && _renderer.HasPropertyBlock())
            {
                MaterialPropertyBlock current = Block();
                _renderer.GetPropertyBlock(current);
                MaterialPropertyBlock rebuilt = _rebuilt ??= new MaterialPropertyBlock();
                rebuilt.Clear();
                CopyOthers(current, rebuilt);
                _renderer.SetPropertyBlock(rebuilt.isEmpty ? null : rebuilt);
            }

            _owned.Clear();
            _dirty = false;
        }

        private void Store(int propertyId, Kind kind, Vector4 value)
        {
            int index = IndexOf(propertyId);
            var property = new Property(propertyId, kind, value);
            if (index >= 0)
            {
                _owned[index] = property;
            }
            else
            {
                _owned.Add(property);
            }

            _dirty = true;
        }

        private int IndexOf(int propertyId)
        {
            for (int i = 0; i < _owned.Count; i++)
            {
                if (_owned[i].Id == propertyId)
                {
                    return i;
                }
            }

            return -1;
        }

        private void CopyOthers(MaterialPropertyBlock from, MaterialPropertyBlock to)
        {
            _materials.Clear();
            _renderer.GetSharedMaterials(_materials);
            for (int m = 0; m < _materials.Count; m++)
            {
                Material material = _materials[m];
                if (material == null || material.shader == null)
                {
                    continue;
                }

                Shader shader = material.shader;
                int count = shader.GetPropertyCount();
                for (int p = 0; p < count; p++)
                {
                    int id = shader.GetPropertyNameId(p);
                    if (Owns(id))
                    {
                        continue;
                    }

                    switch (shader.GetPropertyType(p))
                    {
                        case ShaderPropertyType.Float:
                        case ShaderPropertyType.Range:
                            if (from.HasFloat(id))
                            {
                                to.SetFloat(id, from.GetFloat(id));
                            }

                            break;
                        case ShaderPropertyType.Int:
                            if (from.HasInteger(id))
                            {
                                to.SetInteger(id, from.GetInteger(id));
                            }
                            else if (from.HasFloat(id))
                            {
                                to.SetFloat(id, from.GetFloat(id));
                            }

                            break;
                        case ShaderPropertyType.Color:
                        case ShaderPropertyType.Vector:
                            // Un color se guarda como vector: copiar el vector conserva el valor exacto.
                            if (from.HasVector(id) || from.HasColor(id))
                            {
                                to.SetVector(id, from.GetVector(id));
                            }

                            break;
                        case ShaderPropertyType.Texture:
                            if (from.HasTexture(id))
                            {
                                Texture texture = from.GetTexture(id);
                                if (texture != null)
                                {
                                    to.SetTexture(id, texture);
                                }
                            }

                            break;
                    }
                }
            }

            _materials.Clear();
        }

        private MaterialPropertyBlock Block()
        {
            return _block ??= new MaterialPropertyBlock();
        }

        private static void Write(MaterialPropertyBlock block, in Property property)
        {
            switch (property.Kind)
            {
                case Kind.Float:
                    block.SetFloat(property.Id, property.Value.x);
                    break;
                case Kind.Vector:
                    block.SetVector(property.Id, property.Value);
                    break;
                default:
                    block.SetColor(property.Id, new Color(property.Value.x, property.Value.y, property.Value.z, property.Value.w));
                    break;
            }
        }

        private enum Kind
        {
            Float = 0,
            Vector = 1,
            Color = 2,
        }

        private readonly struct Property
        {
            public readonly int Id;
            public readonly Kind Kind;
            public readonly Vector4 Value;

            public Property(int id, Kind kind, Vector4 value)
            {
                Id = id;
                Kind = kind;
                Value = value;
            }
        }
    }
}
