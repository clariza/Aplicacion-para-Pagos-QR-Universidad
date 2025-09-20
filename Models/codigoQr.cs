using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace WebApp_QR.Models
{
    public class codigoQr
    {
        public string qrId { get; set; }
    }

    public class codigoSolicitud
    {
        public string cod_sol { get; set; }
    }
    public class ImageData
    {
        public string cod_sol { get; set; }
        public string ImageDataUrl { get; set; }
    }
}