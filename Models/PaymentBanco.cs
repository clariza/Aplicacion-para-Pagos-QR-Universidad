using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace WebApp_QR.Models
{
    public class PaymentBanco
    {
        public string qrId { get; set; }
        public string transactionId { get; set; }
        public DateTime paymentDate { get; set; }
        public DateTime paymentTime { get; set; }
        public string currency { get; set; }
        public decimal amount { get; set; }
        public string senderBankCode { get; set; }
        public string senderName { get; set;}
        public string senderAccount { get; set; }
    }
}