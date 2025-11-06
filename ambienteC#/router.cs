public class Router
{
    public string Marca { get; set; }
    public bool Encendido { get; set; }

    public void Encender() => Encendido = true;
    public void Apagar() => Encendido = false;
}
