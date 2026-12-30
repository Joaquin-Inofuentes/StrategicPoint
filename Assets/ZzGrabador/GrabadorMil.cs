// [sub23] Clips de los catalogos Mil en juego: -bot mil_n3 | mil_olas | mil_dominio juegan como n3 / zolas / dominio, con los
// catalogos como vienen de fabrica (se apagan con -vfxmil no -decoradomil no, para comparar).
public partial class Grabador
{
    static string ModoMil(string pedido) => pedido == "mil_n3" ? "n3" : pedido == "mil_olas" ? "zolas" : pedido == "mil_dominio" ? "dominio" : pedido;
}
