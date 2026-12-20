namespace SistemaGestionAportes
{
    public struct Aporte
    {
        // Datos del aporte
        public int Mes;
        public decimal Valor;
        public char FormaPago;
        public bool Estado;

        // Constructor
        public Aporte(int mes, decimal valor,
                      char formaPago, bool estado)
        {
            Mes = mes;
            Valor = valor;
            FormaPago = formaPago;
            Estado = estado;
        }
    }
}