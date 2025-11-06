public class AireAcondicionado
{
    public int Temperatura { get; set; }
    public string Modo { get; set; }
    public bool Encendido { get; set; }

    public void Encender() => Encendido = true;
    public void Apagar() => Encendido = false;
    public void AjustarTemperatura(int nuevaTemp) => Temperatura = nuevaTemp;
}
