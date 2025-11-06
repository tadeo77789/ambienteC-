public class Locker
{
    public int Numero { get; set; }
    public bool Ocupado { get; set; }
    public bool Cerrado { get; set; }

    public void Abrir()
    {
        Cerrado = false;
    }

    public void Cerrar()
    {
        Cerrado = true;
    }

    public void Asignar()
    {
        Ocupado = true;
    }

    public void Liberar()
    {
        Ocupado = false;
    }
}
