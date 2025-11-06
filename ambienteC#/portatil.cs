public class Portatil
{
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public int RamGB { get; set; }
    public bool Encendido { get; set; }

    public void Encender() => Encendido = true;
    public void Apagar() => Encendido = false;
}
