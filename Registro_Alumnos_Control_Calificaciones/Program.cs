namespace SistemaEscolar
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Servicios.SistemaEscolar sistema = new Servicios.SistemaEscolar();
            sistema.Iniciar();
        }
    }
}