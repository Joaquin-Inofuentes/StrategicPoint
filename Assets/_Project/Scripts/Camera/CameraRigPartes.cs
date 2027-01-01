namespace SP.CameraSystem
{
    // Arma las partes de CameraRig, de las que no dependen de nadie a las demas. Solo la usa la fachada.
    internal sealed class CameraRigPartes
    {
        internal readonly CameraRigTransicion transicion;
        internal readonly CameraRigVista vista;
        internal readonly CameraRigPaneo paneo;
        internal readonly CameraRigCuadro cuadro;
        internal readonly CameraRigSeguimiento seguimiento;

        internal CameraRigPartes(CameraRig m)
        {
            transicion = new CameraRigTransicion(m);
            vista = new CameraRigVista(m, transicion);
            paneo = new CameraRigPaneo(m, vista);
            cuadro = new CameraRigCuadro(m, vista, paneo);
            seguimiento = new CameraRigSeguimiento(m, transicion, cuadro);
        }
    }
}
