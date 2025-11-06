public class Monitor
{
    public double TamanoPulgadas { get; set; }
    public string Resolucion { get; set; }
    public bool Encendido { get; set; }

    public void Encender()
    {
        Encendido = true;
    }

    public void Apagar()
    {
        Encendido = false;
    }
}
