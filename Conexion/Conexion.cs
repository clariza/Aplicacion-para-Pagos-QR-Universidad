using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.Odbc;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using WebApp_QR.Models;

namespace WebApp_QR.Conexion
{
    public class Conection
    {

        private OdbcConnection conn;
        private OdbcCommand cmd;
        private string cadena;
        private string DSN;
        private string UID;
        private string PWD;

        public Conection()
        {

            //this.DSN = "Informix Prueba";
            this.DSN = "Informix Produccion";
            this.UID = "informix";
            this.PWD = "informix";
            this.cadena = "DSN=" + DSN + ";UID=" + UID + ";PWD=" + PWD;

        }

        public void openConnection()
        {
            try
            {
                conn = new OdbcConnection(cadena);
                //conn.Open();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void closeConnection()
        {
            try
            {
                conn.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable obtenerListaQr(string query)
        {
            DataTable dTab = new DataTable();
            try {
                conn.Open();
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                conn.Open();
                this.cmd = new OdbcCommand(query, conn);
                OdbcDataAdapter odbcAdapter = new OdbcDataAdapter(cmd);
                odbcAdapter.Fill(dTab);
                conn.Close();
            }
            catch (Exception e)
            {
                //objConexion.closeConnection();
                throw e;
            }
           

            return dTab;
        }
        public DataTable solicitarDatosQR(string cod_solicitud)
        {
            OdbcCommand cmd = new OdbcCommand("{call sp_obtener_solicitud_qr(?)}", conn); //cambiar call factura2
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@transactionid", cod_solicitud);


            DataTable dataTable = new DataTable();
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            conn.Open();
            OdbcDataAdapter adp = new OdbcDataAdapter(cmd);

            adp.Fill(dataTable);
            conn.Close();
            return dataTable;

        }
        public DataTable actualizarDatosQR(string cod_solicitud,string fecha,string vencimiento,string codigo_qr,String estado)
        {
            OdbcCommand cmd = new OdbcCommand("{call sp_actualiza_qr_enviado(?,?,?,?,?)}", conn); //cambiar call factura2
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@codigo_sol", cod_solicitud);
            cmd.Parameters.AddWithValue("@fecha_qr", DateTime.Parse(fecha));
            cmd.Parameters.AddWithValue("@fecha_ven",DateTime.Parse(vencimiento));
            cmd.Parameters.AddWithValue("@codigo_qr", codigo_qr);
            cmd.Parameters.AddWithValue("@estado_qr", estado);


            DataTable dataTable = new DataTable();
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            conn.Open();
            OdbcDataAdapter adp = new OdbcDataAdapter(cmd);

            adp.Fill(dataTable);
            conn.Close();
            return dataTable;

        }
        public DataTable actualizarEstadoQR(string cod_solicitud, string fecha, String estado)
        {
            DataTable dataTable = new DataTable();
            try {

                OdbcCommand cmd = new OdbcCommand("{call academi.sp_actualiza_estado_qr(?,?,?)}", conn); //cambiar call factura2
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@estado_qr", estado);
                cmd.Parameters.AddWithValue("@codigo_sol",Convert.ToInt32(cod_solicitud));
                cmd.Parameters.AddWithValue("@fecha", DateTime.Parse(fecha));
               

                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                conn.Open();
                OdbcDataAdapter adp = new OdbcDataAdapter(cmd);

                adp.Fill(dataTable);
                conn.Close();
            }
            catch (Exception e)
            {
                //objConexion.closeConnection();
                throw e;
            }
           
            return dataTable;

        }
        internal void registrarPagoQr(PaymentBanco payment,string cod_sol)
        {
            try {
                //var monto = Convert.ToDecimal(Decimal.Round(payment.amount));
                OdbcCommand cmd = new OdbcCommand("{call sp_registra_pago_qr(?,?,?,?,?,?,?,?,?,?)}", conn); //cambiar call factura2
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@codigo_sol",Convert.ToInt32(cod_sol));
                cmd.Parameters.AddWithValue("@qr_id", payment.qrId);
                cmd.Parameters.AddWithValue("@tran_id", payment.transactionId);
                cmd.Parameters.AddWithValue("@fecha_pag", DateTime.Parse(payment.paymentDate.Year+"-"+payment.paymentDate.Month+"-"+payment.paymentDate.Day));
                cmd.Parameters.AddWithValue("@hora_pag", payment.paymentDate.ToString("HH:mm:ss"));
                cmd.Parameters.AddWithValue("@moneda_pag", payment.currency);
                cmd.Parameters.AddWithValue("@monto_pag",Convert.ToDouble(payment.amount));
                cmd.Parameters.AddWithValue("@cli_banco", payment.senderBankCode);
                cmd.Parameters.AddWithValue("@cli_nombre", payment.senderName);
                cmd.Parameters.AddWithValue("@cli_cuenta", payment.senderAccount);


                DataTable dataTable = new DataTable();
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                conn.Open();
                OdbcDataAdapter adp = new OdbcDataAdapter(cmd);

                adp.Fill(dataTable);
                conn.Close();
            }

            catch (Exception e)
            {
                //objConexion.closeConnection();
                throw e;
            }

          
        }

        internal void listarPagoQr(DateTime fecha_inicio)
        {
            throw new NotImplementedException();
        }
    }
}


//namespace CD
//    {
//        public class Conexion
//        {
//            #region atributos
       
//            #endregion

         

           
          
//            public DataSet ejecutarDS(string query)
//            {
//                this.cmd = new OdbcCommand(query, conn);
//                OdbcDataAdapter odbcAdapter = new OdbcDataAdapter(cmd);
//                if (conn.State == ConnectionState.Open)
//                {
//                    conn.Close();
//                }
//                conn.Open();
//                DataSet dSet = new DataSet();
//                odbcAdapter.Fill(dSet);
//                conn.Close();
//                return dSet;
//            }
//            public DataTable ejecutar(string query)
//            {
//                this.cmd = new OdbcCommand(query, conn);
//                OdbcDataAdapter odbcAdapter = new OdbcDataAdapter(cmd);
//                if (conn.State == ConnectionState.Open)
//                {
//                    conn.Close();
//                }
//                conn.Open();
//                DataTable dTab = new DataTable();
//                odbcAdapter.Fill(dTab);
//                conn.Close();
//                return dTab;
//            }

//            //public DataTable searchFactOdoo(string query)
//            //{
//            //    this.cmd = new OdbcCommand(query, conn);
//            //    OdbcDataAdapter odbcAdapter = new OdbcDataAdapter(cmd);
//            //    if (conn.State == ConnectionState.Open)
//            //    {
//            //        conn.Close();
//            //    }
//            //    conn.Open();
//            //    DataTable dTab = new DataTable();
//            //    odbcAdapter.Fill(dTab);
//            //    conn.Close();
//            //    return dTab;
//            //}
//            public DataTable ejecutarFactura(int ptransaccion, int pcaja, DateTime pfecha, int registro)
//            {
//                OdbcCommand cmd = new OdbcCommand("{call spObtenerDatosFactura2(?,?,?,?)}", conn); //cambiar call factura2
//                cmd.CommandType = CommandType.StoredProcedure;
//                cmd.Parameters.AddWithValue("@ptransaccion", ptransaccion);
//                cmd.Parameters.AddWithValue("@pcaja", pcaja);
//                cmd.Parameters.AddWithValue("@pfecha", DateTime.ParseExact(pfecha.ToString("yyyy-MM-dd"), "yyyy-MM-dd", CultureInfo.InvariantCulture));
//                cmd.Parameters.AddWithValue("@pregistro", registro);

//                DataTable dataTable = new DataTable();
//                if (conn.State == ConnectionState.Open)
//                {
//                    conn.Close();
//                }
//                conn.Open();
//                OdbcDataAdapter adp = new OdbcDataAdapter(cmd);

//                adp.Fill(dataTable);
//                conn.Close();
//                return dataTable;

//            }
//            public DataTable registrarFacturaOdoo(int reg_est, int fact_nro, DateTime fecha_fact, int fact_siat, DateTime fecha_siat, string estado)
//            {
//                DataTable dataTable = new DataTable();
//                try
//                {


//                    OdbcCommand cmd = new OdbcCommand("{call sp_registra_factura_odoo(?,?,?,?,?,?)}", conn);
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    cmd.Parameters.AddWithValue("@reg_est", Convert.ToInt32(reg_est));
//                    cmd.Parameters.AddWithValue("@fac_nro", Convert.ToInt32(fact_nro));
//                    cmd.Parameters.AddWithValue("@fac_fec", DateTime.ParseExact(fecha_fact.ToString("yyyy-MM-dd"), "yyyy-MM-dd", CultureInfo.InvariantCulture));
//                    cmd.Parameters.AddWithValue("@siat_fac", Convert.ToInt32(fact_siat));
//                    cmd.Parameters.AddWithValue("@siat_fec", DateTime.ParseExact(fecha_siat.ToString("yyyy-MM-dd"), "yyyy-MM-dd", CultureInfo.InvariantCulture));
//                    cmd.Parameters.AddWithValue("@estado", estado);




//                    if (conn.State == ConnectionState.Open)
//                    {
//                        conn.Close();
//                    }
//                    conn.Open();
//                    OdbcDataAdapter adp = new OdbcDataAdapter(cmd);

//                    adp.Fill(dataTable);
//                    conn.Close();

//                }
//                catch (Exception)
//                {
//                    //objConexion.closeConnection();
//                    //  throw;
//                }
//                return dataTable;

//            }

//            public DataTable updateFacturaOdoo(int reg_est, int fact_nro, DateTime fecha_fact, int fact_siat, DateTime fecha_siat, string estado)
//            {
//                DataTable dataTable = new DataTable();
//                // string fechaFactura = fecha_fact.Month + "/" + fecha_fact.Day + "/" + fecha_fact.Year;
//                DateTime fechaFactura = DateTime.ParseExact(fecha_fact.ToString("yyyy-MM-dd"), "yyyy-MM-dd", CultureInfo.InvariantCulture);
//                string fechFactura = fecha_fact.Month + "-" + fecha_fact.Day + "-" + fecha_fact.Year;
//                try
//                {
//                    string query = "update factura_siat set fact_siat= " + fact_siat + ", estado='" + estado + "' where num_fact=" + fact_nro + " and fecha_fact=" + fechFactura;

//                    OdbcCommand cmd = new OdbcCommand(query, conn);

//                    if (conn.State == ConnectionState.Open)
//                    {
//                        conn.Close();
//                    }
//                    conn.Open();
//                    OdbcDataAdapter adp = new OdbcDataAdapter(cmd);

//                    adp.Fill(dataTable);
//                    conn.Close();

//                }
//                catch (Exception)
//                {
//                    //objConexion.closeConnection();
//                    //  throw;
//                }
//                return dataTable;

//            }

//            public DataTable getUserValidator(string nro_cajero)
//            {
//                DataTable dataTable = new DataTable();


//                try
//                {
//                    string query = "select * from usuario_odoo where nro_cajero= " + nro_cajero;

//                    OdbcCommand cmd = new OdbcCommand(query, conn);

//                    if (conn.State == ConnectionState.Open)
//                    {
//                        conn.Close();
//                    }
//                    conn.Open();
//                    OdbcDataAdapter adp = new OdbcDataAdapter(cmd);

//                    adp.Fill(dataTable);
//                    conn.Close();

//                }
//                catch (Exception)
//                {
//                    //objConexion.closeConnection();
//                    //  throw;
//                }
//                return dataTable;

//            }

//            public string Cadena
//            {
//                get { return cadena; }
//                set { cadena = value; }
//            }
//            public string DSN1
//            {
//                get { return DSN; }
//                set { DSN = value; }
//            }

//            public string UID1
//            {
//                get { return UID; }
//                set { UID = value; }
//            }


//            public string PWD1
//            {
//                get { return PWD; }
//                set { PWD = value; }
//            }
//        }
//    }

 
