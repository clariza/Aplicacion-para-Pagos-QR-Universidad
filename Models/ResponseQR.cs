using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using WebApp_QR.Servicio;

namespace WebApp_QR.Models
{
    public class ResponseQR
    {
        public string qrId { get; set; }
        public string qrImage { get; set; }
        public int responseCode { get; set; }
        public string message { get; set; }

        public async Task<ResponseQR> obtenerValoresQRAsync(QR_Baneco qr_object)
        {
            ResponseQR res = new ResponseQR();
            Servicio_API service = new Servicio_API();
            res = await service.SimpleQR(qr_object);
            
            return res;
        }
    }
    public class ResponseEstadoQr
    {

        public int statusQrCode { get; set; }
        public PaymentBanco[] payment { get; set; }
        public int responseCode { get; set; }
        public string message { get; set; }
        public async Task<ResponseEstadoQr> obtenerEstadoQRAsync(string qrId)
        {
            ResponseEstadoQr res = new ResponseEstadoQr();
            Servicio_API service = new Servicio_API();
            res = await service.EstadoQR(qrId);

            return res;
        }
    }
    public class ResponseListaQr
    {

        public PaymentBanco[] paymentList { get; set; }
        public int responseCode { get; set; }
        public string message { get; set; }
        public async Task<ResponseListaQr> obtenerListaQRAsync(DateTime fecha)
        {
            ResponseListaQr res = new ResponseListaQr();
            Servicio_API service = new Servicio_API();
            res = await service.ListaPagadosQR(fecha);

            return res;
        }
    }
    public class ResponseAnuladoQR{
        public int responseCode { get; set; }
        public string message { get; set; }

        public async Task<ResponseAnuladoQR> anularQRAsync(string qrId)
        {
            ResponseAnuladoQR res = new ResponseAnuladoQR();
            Servicio_API service = new Servicio_API();
            res = await service.AnularQR(qrId);

            return res;
        }
    }
}