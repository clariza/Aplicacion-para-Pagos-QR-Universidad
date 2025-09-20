using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp_QR.Models;
using WebApplication15.Models;

namespace WebApplication15.Controllers
{
    public class ReporteController : Controller
    {
        // GET: ReporteController
        public ActionResult Index()
        {
            return View();
        }

        // GET: ReporteController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ReporteController/Create
        public ActionResult Create()
        {
            return View();
        }
        public async Task<IActionResult> GenerarReporteQr([FromBody] DateForm datosForm)
        {
            QR_Baneco qr_baneco_res = new QR_Baneco();
           // ResponseEstadoQr res_estado = new ResponseEstadoQr();
            List<DatosReporte> datos_reporte = new List<DatosReporte>();
            var fecha_inicio = datosForm.fecha_inicio;
            var fecha_final = datosForm.fecha_final;
            datos_reporte = await qr_baneco_res.reportePagosQr(DateTime.Parse(fecha_inicio));
            if (datos_reporte is null)
            {
                //TempData["ErrorMessage"] = "Hubo un error al procesar la solicitud. El pago aun no se ha realizado";
                return Json(new { error = true });
                // return View("Error");
            }
            else
            {
                //TempData["SuccessMessageTitulo"] = "El pago ha sido realizado con exito";
                // TempData["SuccessMessage"] = "Razon Social: " + res_estado.payment[0].senderName + "\n" + "Fecha y hora de Pago: " + res_estado.payment[0].paymentDate + "\n" + "Nro de transaccion: " + res_estado.payment[0].transactionId;
              
                 return Json(new { success = true, lista = datos_reporte });
             }

           
           
            return View();
            // return RedirectToAction("Index", "Home");
        }


    }
}
