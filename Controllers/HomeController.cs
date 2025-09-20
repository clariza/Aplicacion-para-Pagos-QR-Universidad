using Grpc.Core;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApp_QR.Models;
using WebApplication15.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Results;

using WebApp_QR.Conexion;
using System.Text;

using System.IO;
using System.Drawing;
using System.Reflection;
using DocumentFormat.OpenXml.Vml;
using ImageData = WebApp_QR.Models.ImageData;
using DocumentFormat.OpenXml.Drawing;
using static System.Net.Mime.MediaTypeNames;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using System.Data.SqlTypes;
using DocumentFormat.OpenXml.Math;

namespace WebApplication15.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ValidarPago([FromBody] codigoSolicitud datosForm)
        {
            QR_Baneco qr_baneco_es = new QR_Baneco();
            ResponseEstadoQr res_estado = new ResponseEstadoQr();
            var cod_sol = datosForm.cod_sol;
             res_estado = await qr_baneco_es.actualizarPagados_QR(cod_sol);
            if (res_estado is null)
            {
                TempData["ErrorMessage"] = "Hubo un error al procesar la solicitud. El pago aun no se ha realizado";
                return Json(new { error = true });
                // return View("Error");
            }
            else
            {
                TempData["SuccessMessageTitulo"] = "El pago ha sido realizado con exito";
                // TempData["SuccessMessage"] = "Razon Social: " + res_estado.payment[0].senderName + "\n" + "Fecha y hora de Pago: " + res_estado.payment[0].paymentDate + "\n" + "Nro de transaccion: " + res_estado.payment[0].transactionId;
                if (res_estado.statusQrCode == 1)
                {
                    qr_baneco_es.registrarPago(res_estado, cod_sol);
                    return Json(new { success = true, estado = res_estado.statusQrCode });
                }
                    
            }
        
            return View();
            // return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> AnularPago([FromBody] codigoSolicitud datosForm)
        {
            DateTime date_today = DateTime.Now;
            QR_Baneco qr_baneco_es = new QR_Baneco();
            ResponseAnuladoQR res_anulado = new ResponseAnuladoQR();
            var cod_sol = datosForm.cod_sol;
            res_anulado = await qr_baneco_es.anularQR(cod_sol);
            String fecha = date_today.Year + "-" + date_today.Month + "-" + date_today.Day;
            if (res_anulado.responseCode != 0)
            {

                return Json(new { error = true });
            }
            else {
                otrafuncion2(qr_baneco_es,cod_sol,fecha,"AN");
                return Json(new { success = true, estado = res_anulado.responseCode });
            }
         

            return View();
            //// return RedirectToAction("Index", "Home");
        }

        private void otrafuncion2(QR_Baneco qr_baneco_es, string cod_sol, string fecha, string v)
        {
            qr_baneco_es.ActualizaEstado_QR(cod_sol, fecha,"AN");
        }

        [HttpPost]
        public async Task<IActionResult> GenerarQR([FromBody] ImageData datos)
        {
            
           QR_Baneco qr_baneco_es = new QR_Baneco();
            
            DateTime date_today = DateTime.Now;
            var qr_estudiante = new QR_Baneco();
            //var cod_sol=HttpContext.Request.Form["codigo_solicitud"];
            var cod_sol = "";
            cod_sol = datos.cod_sol;
            qr_baneco_es = qr_baneco_es.Obtener_QR(cod_sol);
            String fecha = date_today.Year + "-" + date_today.Month + "-" + date_today.Day;
            String fecha_venc = date_today.Year + "-" + date_today.Month + "-" + date_today.Day;
            if (qr_baneco_es.transactionId != "")
            {
                try
                {
                    var res = await qr_estudiante.obtener_QREstudiante(cod_sol, date_today);
                    if (res.qrImage != "")

                    {
                        string pdfFilePath = "wwwroot/images/pdf_generated/output.pdf";
                        var bytes = Convert.FromBase64String(res.qrImage);
                       // File.WriteAllBytes("wwwroot/images/QR_Generated/qr.png", bytes);
                       // new File.WriteAllBytes("wwwroot/images/QR_Generated/qr.png", qrBytes);
                        using (var imageFile = new FileStream("wwwroot/images/QR_Generated/qr.png", FileMode.Create))
                        {
                            imageFile.Write(bytes, 0, bytes.Length);

                            imageFile.Flush();


                        }
                        byte[] imageBytes = Convert.FromBase64String(datos.ImageDataUrl);

                        //Actualizando estado del Qr
                        otraFuncion(qr_baneco_es,cod_sol,fecha,fecha_venc,res.qrId);
                        

                        return Ok(new { success = true, message = "Imagen modificada con éxito",img64= res.qrImage });
                    }
                    
                }
                catch (Exception e)
                {
                    return StatusCode(500, "Error interno: " + e.Message);
                    Console.WriteLine(e);
                    //  Block of code to handle errors
                }
                

            }
            else {

                TempData["ErrorMessage"] = "Hubo un error al procesar la solicitud.No existe la solicitud requerida o el qr ya fue generado ";
                return Error();

            }

            return View();

            // return View("Home");
        }

        private void otraFuncion(QR_Baneco qr_baneco_es, string cod_sol, string fecha, string fecha_venc, string qrId)
        {
            qr_baneco_es.ActualizarEstado_QR(cod_sol, fecha, fecha_venc, qrId, "EN");
        }

        public System.Drawing.Image Base64ToImage(string base64String)
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
            ms.Write(imageBytes, 0, imageBytes.Length);
            System.Drawing.Image image = System.Drawing.Image.FromStream(ms, true);
            return image;
        }
        [HttpGet]
        public IActionResult FormsTest()
        {
            return View();
        }

        [HttpPost]
        public IActionResult FormsTestPost()
        {

            return RedirectToAction("Index", "Home");
            //return Content("Hello, " + HttpContext.Request.Form["UserName"] + ". You are " + HttpContext.Request.Form["UserAge"] + " years old!");
        }

        public IActionResult MostrarMensaje()
        {
            //TempData["SuccessMessage"] = "El pago se ha realizado con exito";
            return RedirectToAction("Index", "Home");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}