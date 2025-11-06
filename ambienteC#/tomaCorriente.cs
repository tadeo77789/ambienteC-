public class TomaCorriente
{
    public int Voltaje { get; set; }
    public bool EstaEncendida { get; set; }

    public void Encender()
    {
        EstaEncendida = true;
        Console.WriteLine("⚡ La toma corriente está encendida.");
    }

    public void Apagar()
    {
        EstaEncendida = false;
        Console.WriteLine("🚫 La toma corriente está apagada.");
    }
}
