using System;

namespace Ambiente
{
    internal class Program
    {
        static void Main(string[] args)
        {

            AireAcondicionado aire = new AireAcondicionado();
            CableDePoder cablePoder = new CableDePoder();
            CableHdmi cableHdmi = new CableHdmi();
            Desinfectante desinfectante = new Desinfectante();
            Estudiante estudiante = new Estudiante();
            Impresora impresora = new Impresora();
            Locker locker = new Locker();
            Luz luz = new Luz();
            Mesa mesa = new Mesa();
            Monitor monitor = new Monitor();
            Mouse mouse = new Mouse();
            Portatil portatil = new Portatil();
            Profesor profesor = new Profesor();
            Puerta puerta = new Puerta();
            Router router = new Router();
            Silla silla = new Silla();
            Tablero tablero = new Tablero();
            Teclado teclado = new Teclado();
            TomaCorriente toma = new TomaCorriente();
            Ventana ventana = new Ventana();

            Console.WriteLine("Objetos creados exitosamente.");
        }
    }
}
