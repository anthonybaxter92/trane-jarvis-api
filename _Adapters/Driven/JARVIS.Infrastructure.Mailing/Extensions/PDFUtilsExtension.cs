using JARVIS.Infrastructure.Mailing.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wkhtmltopdf.NetCore;

namespace JARVIS.Infrastructure.Mailing.Extensions
{
    public class PDFUtilsExtension
    {

        /// <summary>
        /// ConvertHtmlToPdf
        /// </summary>
        /// <param name="generatePdf"></param>
        /// <param name="html"></param>
        /// <returns></returns>
        public static ResultStreamMessageDTO ConvertHtmlToPdf(IGeneratePdf generatePdf, string html)
        {
            ResultStreamMessageDTO res = new ResultStreamMessageDTO();
            res.StreamObject = null;
           
            var options = new ConvertOptions
            ();

            generatePdf.SetConvertOptions(options);

            var pdf = generatePdf.GetPDF(html);
            var pdfStream = new System.IO.MemoryStream();
            pdfStream.Write(pdf, 0, pdf.Length);
            pdfStream.Position = 0;
            res.Message = String.Empty;
            res.StreamObject = pdfStream;
            return res;


        }
    }
}
