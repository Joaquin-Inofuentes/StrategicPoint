using UnityEngine;

namespace SP.Zombis
{
    // Arma el decorado del nivel (mallas combinadas, sin choques) al entrar en la escena.
    public sealed class VestuarioDeEscena : MonoBehaviour
    {
        public string Tema;
        public ParedVestida[] Paredes;
        public Vector4[] Techos;
        public float[] Alturas;
        public Vector3[] Rocas;

        void Start() => VestuarioZombi.Vestir(this);
    }
}
