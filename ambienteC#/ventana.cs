public class Ventana
{
    public string Tipo { get; set; } 
    public bool Abierta { get; set; }

    public void Abrir() => Abierta = true;
    public void Cerrar() => Abierta = false;
}
