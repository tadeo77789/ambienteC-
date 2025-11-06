public class Impresora
{
    public string Tipo { get; set; }
    public int PapelDisponible { get; set; }
    public bool Encendida { get; set; }

    public void Imprimir()
    {
        if (Encendida && PapelDisponible > 0)
        {
            PapelDisponible--;
        }
    }

    public void CargarPapel(int cantidad)
    {
        PapelDisponible += cantidad;
    }
}
