namespace Inmobiliaria
{
    internal class Barrio
    {
        public string Nombre { get; private set; }
        public double ValorMetroCuadrado { get; private set; }
        public bool EsPeligroso { get; private set; }

        public Barrio(string nombre, double valor, bool peligroso)
        {
            Nombre = nombre;
            ValorMetroCuadrado = valor;
            EsPeligroso = peligroso;
        }
    }
}
