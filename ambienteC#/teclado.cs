public class Teclado
{
    public string Idioma { get; set; }
    public int Teclas { get; set; }
    public bool TieneLuz { get; set; }

    public void ActivarLuz()
    {
        TieneLuz = true;
    }

    public void DesactivarLuz()
    {
        TieneLuz = false;
    }
}
