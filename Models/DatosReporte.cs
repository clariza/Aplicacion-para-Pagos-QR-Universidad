namespace WebApplication15.Models
{
    public class DatosReporte
    {
        public string transaccion { get; set; }
        public string registro { get; set; }
        public string nombre_depositante { get; set; }   
        public decimal monto { get; set; }
        public string fecha { get; set; }
        public int nro_cajero { get; set; }

    }
}
