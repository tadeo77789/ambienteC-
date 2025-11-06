public class CableDePoder
{
    public double LongitudMetros { get; set; }
    public bool Conectado { get; set; }
    public bool Funcional { get; set; }

    public void Conectar()
    {
        Conectado = true;
    }

    public void Desconectar()
    {
        Conectado = false;
    }

    public void ReportarDanado()
    {
        Funcional = false;
    }
}
