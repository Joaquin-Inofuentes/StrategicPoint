using SP.Core;
using SP.Efectos;
using UnityEngine;

namespace SP.EditorTools
{
    // COH-EFX-26..30 (P3.13, P3.14): disparador, tope, vida, influencia y apagado, sin modo Play.
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-EFX-26")]
        public static string Efx26_Reflectores()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB26_Reflectores>();
            var foco = banco.Objeto(new Vector3(0f, 6f, 0f)).AddComponent<Light>();
            foco.type = LightType.Spot;
            foco.spotAngle = 18f;
            foco.range = 30f;
            CB26_Reflectores.Registrar(foco);
            try
            {
                banco.Correr(1.5f);
                if (efecto.Instancias != 1 || efecto.Motas == 0) return $"haces {efecto.Instancias}, motas {efecto.Motas}";
                if (efecto.Motas > efecto.Tope.Particulas) return "supero el tope de motas";
                CB2630Ojo.Prueba = foco.transform.position + foco.transform.forward * 8f;
                banco.Correr(0.2f);
                if (efecto.Destellos != 1) return "no destella al apuntar a la camara";
                foco.enabled = false;
                banco.Correr(0.2f);
                if (efecto.Instancias != 0) return "apagado el foco sigue el haz";
                return banco.Apagado("CB-26");
            }
            finally
            {
                CB26_Reflectores.Olvidar(foco);
                CB2630Ojo.Prueba = null;
            }
        }

        [Coherencia("COH-EFX-27")]
        public static string Efx27_Insectos()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB27_Insectos>();
            var lampara = banco.Objeto(new Vector3(8f, 4f, 0f)).transform;
            CB27_Insectos.RegistrarLampara(lampara);
            CB27_Insectos.RegistrarClaro(Vector3.zero);
            try
            {
                banco.Correr(3f);
                if (efecto.Instancias != 2 || efecto.Insectos == 0) return $"grupos {efecto.Instancias}, insectos {efecto.Insectos}";
                if (efecto.LuciernagasEncendidas == 0) return "las luciernagas no brillan en calma";
                EventBus.Instance.Publish(new GrenadeExplodedEvent(0, new Vector3(10f, 0f, 0f)));
                banco.Correr(0.3f);
                if (efecto.LuciernagasEncendidas != 0) return "no se apagan con una explosion cercana";
                banco.Correr(CB27_Insectos.SegundosApagadas + CB27_Insectos.SegundosDeRegreso + 1f);
                if (efecto.LuciernagasEncendidas == 0) return "no vuelven a brillar";
                for (int i = 0; i < 40; i++) CB27_Insectos.RegistrarClaro(new Vector3(i * 3f, 0f, 20f));
                banco.Correr(2.5f);
                if (efecto.Instancias > efecto.Tope.Instancias || efecto.Insectos > efecto.Tope.Particulas) return "supero el tope";
                return banco.Apagado("CB-27");
            }
            finally { CB27_Insectos.QuitarAnotados(); }
        }

        [Coherencia("COH-EFX-28")]
        public static string Efx28_Viento()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB28_Viento>();
            CB2630Ojo.Prueba = new Vector3(0f, 2f, 0f);
            try
            {
                var antes = banco.Director.Contexto.Viento;
                banco.Correr(3f);
                if (efecto.Rafagas == 0 || efecto.Arrastrados == 0) return $"rafagas {efecto.Rafagas}, arrastrados {efecto.Arrastrados}";
                if (efecto.Arrastrados > efecto.Tope.Particulas) return "supero el tope";
                if ((banco.Director.Contexto.Viento - antes).sqrMagnitude < 0.001f) return "no mueve el viento compartido";
                var punto = new Vector3(3f, 0f, 0f);
                var general = CB28_Viento.VientoEn(punto);
                EventBus.Instance.Publish(new GrenadeExplodedEvent(0, Vector3.zero));
                if (efecto.Instancias != 1 || CB28_Viento.VientoEn(punto).x <= general.x + 1f) return "la explosion no empuja";
                for (int i = 0; i < 20; i++) CB28_Viento.Impulso(Vector3.zero, 5f, 8f);
                if (efecto.Instancias > efecto.Tope.Instancias) return "supero el tope de impulsos";
                banco.Correr(2f);
                if (efecto.Instancias != 0) return "los impulsos no terminan";
                return banco.Apagado("CB-28");
            }
            finally { CB2630Ojo.Prueba = null; }
        }

        [Coherencia("COH-EFX-29")]
        public static string Efx29_Frente()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB29_FrenteLejano>();
            efecto.Automatica = false;
            int fijos = efecto.Instancias;
            if (fijos == 0) return "sin incendios en el horizonte";
            efecto.Fogonear();
            efecto.Disparar();
            banco.Correr(1f);
            if (efecto.Trazadoras == 0 || efecto.Trazadoras > efecto.Tope.Particulas) return "trazadoras: " + efecto.Trazadoras;
            if (efecto.TruenosSonados != 0) return "el trueno no llega con retardo";
            banco.Correr(2f);
            if (efecto.TruenosSonados == 0) return "el trueno no llega";
            for (int i = 0; i < 40; i++) efecto.Fogonear();
            if (efecto.Instancias > efecto.Tope.Instancias) return "supero el tope";
            banco.Correr(0.6f);
            if (efecto.Instancias != fijos) return "los fogonazos no terminan";
            return banco.Apagado("CB-29");
        }

        [Coherencia("COH-EFX-30")]
        public static string Efx30_Tormenta()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB30_Tormenta>();
            efecto.Automatica = false;
            CB2630Ojo.Prueba = new Vector3(0f, 2f, 0f);
            try
            {
                banco.Correr(1f);
                if (!efecto.Lloviendo || efecto.Gotas == 0 || efecto.Gotas > efecto.Tope.Particulas) return $"lluvia {efecto.Lloviendo}, gotas {efecto.Gotas}";
                efecto.Relampaguear(0);
                banco.Correr(0.05f, 0.05f);
                if (efecto.BrilloActual <= 0f || !InfluenciaDeCampo.Consultar(TipoDeInfluencia.Luz, Vector3.zero)) return "el relampago no alumbra ni revela";
                banco.Correr(0.5f, 0.05f);
                if (efecto.BrilloActual > 0f || InfluenciaDeCampo.Consultar(TipoDeInfluencia.Luz, Vector3.zero)) return "revela mas de 0,4 s";
                banco.Correr(0.6f, 0.05f);
                if (efecto.Truenos != 1 || InfluenciaDeCampo.FactorDeOido >= 1f) return "el trueno no tapa el ruido";
                banco.Correr(CB30_Tormenta.SegundosDeTrueno + 0.2f, 0.05f);
                if (!Mathf.Approximately(InfluenciaDeCampo.FactorDeOido, 1f)) return "el oido no vuelve: " + InfluenciaDeCampo.FactorDeOido;
                if (efecto.Instancias != 0) return "quedan rayos vivos";
                for (int i = 0; i < 20; i++) efecto.Relampaguear();
                if (efecto.Instancias > efecto.Tope.Instancias) return "supero el tope";
                return banco.Apagado("CB-30");
            }
            finally { CB2630Ojo.Prueba = null; }
        }
    }
}
