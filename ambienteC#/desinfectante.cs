public class Desinfectante
{
    public string Tipo { get; set; } 
    public int CantidadML { get; set; }
    public bool Disponible { get; set; }

    public void Usar(int ml)
    {
        if (CantidadML >= ml)
        {
            CantidadML -= ml;
            if (CantidadML == 0) Disponible = false;
        }
    }

    public void Recargar(int ml)
    {
        CantidadML += ml;
        Disponible = true;
    }
}
