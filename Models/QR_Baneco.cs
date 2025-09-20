using System;
using System.Data;
using System.Globalization;
using WebApp_QR.Conexion;
using WebApplication15.Models;

namespace WebApp_QR.Models
{
    public class QR_Baneco
    {
        public string transactionId { get; set; }
        public string accountCredit { get; set; }
        public string currency { get; set; }
        public decimal amount { get; set; }
        public string description { get; set; }
        public string dueDate { get; set; }
        public bool singleUse { get; set; }
        public bool modifyAmount { get; set; } = false;

        internal QR_Baneco Obtener_QR(string cod_solicitud)
        {
            QR_Baneco qr_baneco_obj = new QR_Baneco();
            Conection objConexion = new Conection();
            objConexion.openConnection();
            //obteniendo datos para solicitar QR
            DataTable dTab = objConexion.solicitarDatosQR(cod_solicitud);
            DateTime fecha_actual = DateTime.ParseExact(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd 00:00:00")).ToString("yyyy-MM-dd"), "yyyy-MM-dd", CultureInfo.InvariantCulture);
            objConexion.closeConnection();
            try
            {
                if (dTab.Rows.Count > 0)
                {

                    foreach (DataRow r in dTab.Rows)
                    {
                        qr_baneco_obj.transactionId = r["transactionid"].ToString().Trim();
                        qr_baneco_obj.accountCredit = r["accountcredit"].ToString().Trim();
                        //qr_baneco_obj.accountCredit = 
                        qr_baneco_obj.currency = r["currency"].ToString();
                        qr_baneco_obj.amount = Convert.ToDecimal(r["amount"]);
                        qr_baneco_obj.description = r["description"].ToString().Trim();
                        qr_baneco_obj.dueDate = fecha_actual.Year + "-" + fecha_actual.Month + "-" + fecha_actual.Day;
                        qr_baneco_obj.singleUse = Convert.ToBoolean(r["singleuse"]);
                        qr_baneco_obj.modifyAmount = false;

                    }


                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                //  Block of code to handle errors
            }


            return qr_baneco_obj;

        }


        internal void ActualizarEstado_QR(string cod_solicitud, string fecha, string vencimiento, String codigo_qr, string estado)
        {
            QR_Baneco qr_baneco_obj = new QR_Baneco();
            Conection objConexion = new Conection();
            objConexion.openConnection();
            //obteniendo datos para solicitar QR
            DataTable dTab = objConexion.actualizarDatosQR(cod_solicitud, fecha, vencimiento, codigo_qr, estado);

            objConexion.closeConnection();
            if (dTab.Rows.Count > 0)
            {



            }

            //return qr_baneco_obj;

        }
        internal void ActualizaEstado_QR(string cod_solicitud, string fecha, string estado)
        {
            QR_Baneco qr_baneco_obj = new QR_Baneco();
            Conection objConexion = new Conection();
            objConexion.openConnection();
            //obteniendo datos para solicitar QR
            DataTable dTab = objConexion.actualizarEstadoQR(cod_solicitud, fecha, estado);

            objConexion.closeConnection();
            if (dTab.Rows.Count > 0)
            {



            }

            //return qr_baneco_obj;

        }

        internal async Task<ResponseEstadoQr> actualizarPagados_QR(string cod_sol)
        {
            ResponseEstadoQr response_estado_qr = new ResponseEstadoQr();
            Conection objConexion = new Conection();
            objConexion.openConnection();
            DateTime fecha_actual = DateTime.ParseExact(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd 00:00:00")).ToString("yyyy-MM-dd"), "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var query = "SELECT * FROM academi.wlista_qr_enviados where codigo_sol=" + cod_sol + ";";
            //obteniendo datos para solicitar QR
            DataTable dTab = objConexion.obtenerListaQr(query);

            objConexion.closeConnection();
            // response_estado_qr = await response_estado_qr.obtenerEstadoQRAsync();

            Console.WriteLine("si funciona");
            if (dTab.Rows.Count > 0)
            {
                foreach (DataRow r in dTab.Rows)
                {
                    if (DateTime.Compare(Convert.ToDateTime(r["fecha_venc"].ToString()), fecha_actual) < 0)
                    {
                        objConexion.openConnection();
                        objConexion.actualizarEstadoQR(cod_sol, r["fecha_venc"].ToString(), "VE");
                        objConexion.closeConnection();
                    }
                    else
                    {
                        //response_estado_qr.
                        response_estado_qr = await response_estado_qr.obtenerEstadoQRAsync(r["codigo_qr"].ToString());
                        //if(response_estado_qr.statusQrCode==0){

                        //}
                        // Console.WriteLine(response_estado_qr.statusQrCode);
                    }
                }
                //  response_estado_qr = await response_estado_qr.obtenerEstadoQRAsync();




            }
            return response_estado_qr;
        }

        internal async Task<ResponseEstadoQr> getEstado_QR(string cod_sol)
        {
            ResponseEstadoQr response_estado_qr = new ResponseEstadoQr();
            Conection objConexion = new Conection();
            objConexion.openConnection();
            DateTime fecha_actual = DateTime.ParseExact(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd 00:00:00")).ToString("yyyy-MM-dd"), "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var query = "SELECT * FROM academi.wlista_qr_enviados where codigo_sol=" + cod_sol + ";";
            //obteniendo datos para solicitar QR
            DataTable dTab = objConexion.obtenerListaQr(query);

            objConexion.closeConnection();
            // response_estado_qr = await response_estado_qr.obtenerEstadoQRAsync();

            Console.WriteLine("si funciona");
            if (dTab.Rows.Count > 0)
            {
                foreach (DataRow r in dTab.Rows)
                {
                    if (DateTime.Compare(Convert.ToDateTime(r["fecha_venc"].ToString()), fecha_actual) < 0)
                    {
                        objConexion.openConnection();
                        objConexion.actualizarEstadoQR(cod_sol, r["fecha_venc"].ToString(), "VE");
                        objConexion.closeConnection();
                    }
                    else
                    {
                        //response_estado_qr.
                        response_estado_qr = await response_estado_qr.obtenerEstadoQRAsync(r["codigo_qr"].ToString());
                        //if(response_estado_qr.statusQrCode==0){

                        //}
                        // Console.WriteLine(response_estado_qr.statusQrCode);
                    }
                }
                //  response_estado_qr = await response_estado_qr.obtenerEstadoQRAsync();




            }
            return response_estado_qr;
        }


        internal async Task<ResponseQR> obtener_QREstudiante(string cod_solicitud, DateTime date_today)
        {
            var image = "";
            ResponseQR response_qr = new ResponseQR();
            QR_Baneco qr_baneco_es = new QR_Baneco();
            qr_baneco_es = this.Obtener_QR(cod_solicitud);
            String fecha = date_today.Year + "-" + date_today.Month + "-" + date_today.Day;
            //modificar fecha si es ultimo dia del mes como 31,30 o 29 .......

            String fecha_venc = date_today.Year + "-" + date_today.Month + "-" + date_today.Day;

            try
            {
                response_qr = await response_qr.obtenerValoresQRAsync(qr_baneco_es);
                image = response_qr.qrImage;
                Console.WriteLine(response_qr.qrImage);
                //if (image != "")
                //{
                //    Base64ToImage(image).Save(Server.MapPath("/Images/QR_Generated/Qr.jpg"));
                //    Image1.ImageUrl = "/Images/QR_Generated/Qr.jpg";
                //    qr_baneco_es.ActualizarEstado_QR(cod_solicitud, fecha, fecha_venc, response_qr.qrId, "EN");
                //}
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                //  Block of code to handle errors
            }
            return response_qr;
        }
        internal async Task<ResponseAnuladoQR> anularQR(string cod_solicitud)
        {
            
            ResponseAnuladoQR response_anulado_qr = new ResponseAnuladoQR();
            QR_Baneco qr_baneco_es = new QR_Baneco();
            Conection objConexion = new Conection();
            objConexion.openConnection();
            var query = "SELECT codigo_qr FROM academi.wlista_qr_enviados where codigo_sol=" + cod_solicitud + ";";
            //obteniendo datos para solicitar QR
            DataTable dTab = objConexion.obtenerListaQr(query);
            objConexion.closeConnection();
            if (dTab.Rows.Count > 0)
            {
                foreach (DataRow r in dTab.Rows)
                {
                    try
                    {
                        response_anulado_qr = await response_anulado_qr.anularQRAsync(r["codigo_qr"].ToString());

                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                        //  Block of code to handle errors
                    }
                }
            }
            
            return response_anulado_qr;
        }
        internal void registrarPago(ResponseEstadoQr responseEstadoQr, string codSol)
        {
            Conection objConexion = new Conection();
            objConexion.openConnection();
            objConexion.registrarPagoQr(responseEstadoQr.payment[0], codSol);
            objConexion.closeConnection();
            //throw new NotImplementedException();
        }

        internal async Task<List<DatosReporte>> reportePagosQr(DateTime fecha_inicio)
        {
            var image = "";
            ResponseListaQr response_qr = new ResponseListaQr();
            QR_Baneco qr_baneco_es = new QR_Baneco();
            List<DatosReporte> lista_solicitudes = new List<DatosReporte>();
            ResponseListaQr lista_qr_api = new ResponseListaQr();
            Conection objConexion = new Conection();
            objConexion.openConnection();
            string fecha_formated =  fecha_inicio.Month + "-" + fecha_inicio.Day+ "-"+ fecha_inicio.Year;
            DateTime fecha_actual = DateTime.ParseExact(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")).ToString("yyyy-MM-dd"), "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var query = "select * from academi.solicitud_qr where fecha_envio='"+fecha_formated+"' and estado='PA' order by id_qr;";
            //obteniendo datos para solicitar QR
            DataTable dTab = objConexion.obtenerListaQr(query);

            objConexion.closeConnection();

            try
            {
                lista_qr_api = await response_qr.obtenerListaQRAsync(fecha_inicio);



                if (dTab.Rows.Count > 0)
                {
                    foreach (DataRow r in dTab.Rows)
                    {
                        DatosReporte reporte_res= new DatosReporte();
                        PaymentBanco payment_banco = lista_qr_api.paymentList.FirstOrDefault(p => p.qrId == r["id_qr"].ToString());

                        if(payment_banco is not null){
                            reporte_res.registro = r["reg"].ToString();
                            reporte_res.transaccion = payment_banco.transactionId;
                            reporte_res.nombre_depositante = payment_banco.senderName;
                            reporte_res.nro_cajero =Convert.ToInt32(r["nro_cajero"]);
                            reporte_res.fecha = payment_banco.paymentDate.ToString("yyyy-MM-dd");
                            reporte_res.monto = Convert.ToDecimal(payment_banco.amount);
                        }
                        
                       lista_solicitudes.Add(reporte_res);
                    }
                    //  response_estado_qr = await response_estado_qr.obtenerEstadoQRAsync();




                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                //  Block of code to handle errors
            }

            return lista_solicitudes;
       
        }

       

    }
}
