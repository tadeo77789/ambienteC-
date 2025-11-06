public class CableHdmi
{
    public string Longitud { get; set; }
    public bool Es4K { get; set; }

    public void Conectar()
    {
        Console.WriteLine("🔌 Cable HDMI conectado.");
    }
}
