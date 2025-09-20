using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing.Printing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using WebApp_QR.Models;

namespace WebApp_QR.Servicio
{
 
    public class Servicio_API : ApiController
    {
        private static string _usuario;
        private static string _clave;
        private static string _baseURL;
        private static string _token;
        private static string _accountCredit;

        public Servicio_API()
        {
            // var builder = ConfigurationBuilderSettings().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();
            _usuario = "A3090510";
            _clave = "3mbA4UOc4zU7ht/gO9WvZC6MKLvFtfXoN2JmVegIhHs=";
            _accountCredit = "eBnb6v/gA67fZGkjPtc3Kp+stYRwsB2JZ6YPEzHY3yE=";
            //builder.GetSection("ApiSettings:usuario").Value;
            //_clave = builder.GetSection("ApiSettings:clave").Value;
            //_baseURL = "https://apimktdesa.baneco.com.bo/ApiGateway/";
            _baseURL = "https://apimkt.baneco.com.bo/ApiGateway/";
            //_baseURL = builder.GetSection("ApiSettings:baseURL").Value;

        }
        public async Task Autenticar()
        {

            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL);
            var credenciales = new Credential() { userName = _usuario, password = _clave };
            var content = new StringContent(JsonConvert.SerializeObject(credenciales), Encoding.UTF8, "application/json");
            var response = await cliente.PostAsync("api/authentication/authenticate", content);
            var json_respuesta = await response.Content.ReadAsStringAsync();
            var resultado = JsonConvert.DeserializeObject<ResponseCredential>(json_respuesta);
            _token = resultado.token;


        }
        public async Task<ResponseQR> SimpleQR(QR_Baneco QR_Object)
        {
            ResponseQR response_qr = null;
            await Autenticar();
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL);
            QR_Object.accountCredit = _accountCredit;
            //QR_Object.description = "SOL: 1 ESTUDIANTE: EDU - 200201034 VILLALPANDO CUISA SOFIA";
            var content_qr = new StringContent(JsonConvert.SerializeObject(QR_Object), Encoding.UTF8, "application/json");
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);


            //var content_qr = new StringContent(JsonConvert.SerializeObject(data_test), Encoding.UTF8, "application/json");

            //var response = await cliente.PostAsync("api/qrsimple/generateQR", content_qr);

            var response = await cliente.GetAsync("api/qrsimple/generateQR");
            if (response.IsSuccessStatusCode)
            {
                var json_response = await response.Content.ReadAsStringAsync();
                response_qr = JsonConvert.DeserializeObject<ResponseQR>(json_response);
            }
            return response_qr;



        }

        public async Task<ResponseEstadoQr> EstadoQR(string qr_Id)
        {
            ResponseEstadoQr response_status_qr = null;
            await Autenticar();
            var headerRequest = "Bearer " + _token;
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Get, "https://apimkt.baneco.com.bo/ApiGateway/api/qrsimple/statusQR");
            request.Headers.Add("Authorization", headerRequest);
            var qrIdValue = qr_Id;
            var content = new StringContent($"{{\r\n\"qrId\": \"{qrIdValue}\"\r\n}}", null, "application/json");
            //var content = new StringContent("{\r\n\"qrId\": \"24012101016730000003\"\r\n}", null, "application/json");
            request.Content = content;
            var response = await client.SendAsync(request);
            //response.EnsureSuccessStatusCode();
            var res = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var json_response = response.Content.ToString();
                response_status_qr = JsonConvert.DeserializeObject<ResponseEstadoQr>(res);
            }
            return response_status_qr;



        }
        public async Task<ResponseAnuladoQR> AnularQR(string qr_Id)
        {
            ResponseAnuladoQR response_cancel_qr = null;
            await Autenticar();
            var headerRequest = "Bearer " + _token;
            var cliente = new HttpClient();
           
            var request = new HttpRequestMessage(HttpMethod.Delete, "https://apimkt.baneco.com.bo/ApiGateway/api/qrsimple/cancelQR");
            var deleteObject = new
            {
                qrId = qr_Id
            };

            var stringContent = new StringContent(JsonConvert.SerializeObject(deleteObject), Encoding.UTF8, "application/json");
            request.Headers.Add("Authorization", headerRequest);
            request.Content = stringContent;
            //var response = cliente.Send(request);
            var response = await cliente.SendAsync(request);
            //response.EnsureSuccessStatusCode();
            var res = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var json_response = response.Content.ToString();
                response_cancel_qr = JsonConvert.DeserializeObject<ResponseAnuladoQR>(res);
            }
            return response_cancel_qr;

        }

       

        internal async Task<ResponseListaQr> ListaPagadosQR(DateTime fecha)
        {

            ResponseListaQr response_status_qr = null;
            await Autenticar();
            var headerRequest = "Bearer " + _token;
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Get, "https://apimkt.baneco.com.bo/ApiGateway/api/qrsimple/paidQR");
            request.Headers.Add("Authorization", headerRequest);
            var payment_date = fecha;
            var content = new StringContent($"{{\r\n\"paymentDate\": \"{payment_date}\"\r\n}}", null, "application/json");
            //var content = new StringContent("{\r\n\"qrId\": \"24012101016730000003\"\r\n}", null, "application/json");
            request.Content = content;
            var response = await client.SendAsync(request);
            //response.EnsureSuccessStatusCode();
            var res = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var json_response = response.Content.ToString();
                response_status_qr = JsonConvert.DeserializeObject<ResponseListaQr>(res);
            }
            return response_status_qr;
        }
    }

}