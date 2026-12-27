using System.Collections;
using UnityEngine;
using SP.Vida.Fauna;

// -bot vidaani: el banco de animales dentro del juego compilado (mismos argumentos -vidafam/-vidaids/-vidavideo).
public partial class Grabador
{
    IEnumerator VidaAnimales()
    {
        bool fin = false;
        new GameObject("Banco").AddComponent<BancoAnimales>().Terminado = () => fin = true;
        while (!fin) yield return null;
    }
}
