using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;

using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Imaging;

namespace GenerateCodeQR
{
    public class QRCode
    {
        private string invoiceNumber;
        private string dateInvoice;
        private string nit;
        private string documentNumber;
        private string invoiceValue;
        private string taxValue;
        private string otherTaxValue;
        private string otherTaxesValue;
        private string cufe;

        public string InvoiceNumber
        {
            get
            {
                return invoiceNumber;
            }

            set
            {
                invoiceNumber = value;
            }
        }

        public string DateInvoice
        {
            get
            {
                return dateInvoice;
            }

            set
            {
                dateInvoice = value;
            }
        }

        public string Nit
        {
            get
            {
                return nit;
            }

            set
            {
                nit = value;
            }
        }

        public string DocumentNumber
        {
            get
            {
                return documentNumber;
            }

            set
            {
                documentNumber = value;
            }
        }

        public string InvoiceValue
        {
            get
            {
                return invoiceValue;
            }

            set
            {
                invoiceValue = value;
            }
        }

        public string TaxValue
        {
            get
            {
                return taxValue;
            }

            set
            {
                taxValue = value;
            }
        }

        public string OtherTaxValue
        {
            get
            {
                return otherTaxValue;
            }

            set
            {
                otherTaxValue = value;
            }
        }

        public string OtherTaxesValue
        {
            get
            {
                return otherTaxesValue;
            }

            set
            {
                otherTaxesValue = value;
            }
        }

        public string Cufe
        {
            get
            {
                return cufe;
            }

            set
            {
                cufe = value;
            }
        }

        public byte[] GetCodeQR()
        {
            int imgLength = 0;
            byte[] bytes = new byte[0];
            string content = "";
            content=CreateContent();
            
            QrEncoder encoder = new QrEncoder(ErrorCorrectionLevel.H);
            QrCode qr = encoder.Encode(content);
            GraphicsRenderer render = new GraphicsRenderer(new FixedModuleSize(8, QuietZoneModules.Two), Brushes.Black, Brushes.White);
            using (FileStream fs = new FileStream(Application.StartupPath + @"\code.png", FileMode.Create))
            {
                render.WriteToStream(qr.Matrix, ImageFormat.Png, fs);
                imgLength = Convert.ToInt32(fs.Length);
                bytes = new byte[imgLength];
                fs.Read(bytes, 0, imgLength);

            }



            return bytes;

        }

        private string CreateContent()
        {
            string res = "";
            res += "NumFac: "+invoiceNumber;
            res += "\nFecFac: " + dateInvoice;
            res += "\nNitFac: " + nit;
            res += "\nDocAdq: " + documentNumber;
            res += "\nValFac: " + invoiceValue;
            res += "\nValIva: " + taxValue;
            res += "\nValOtroImp: " + OtherTaxValue;
            res += "\nValFacim: " + otherTaxesValue;
            res += "\nCUFE: " + cufe;

            return res;
        }
    }
}
