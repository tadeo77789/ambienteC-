public class Mouse
{
    public string Tipo { get; set; }
    public int Dpi { get; set; }
    public bool Conectado { get; set; }

    public void Conectar()
    {
        Conectado = true;
    }

    public void Desconectar()
    {
        Conectado = false;
    }
}
