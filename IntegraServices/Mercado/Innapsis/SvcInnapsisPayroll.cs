using IntegraServices.Mercado.Innapsis.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace IntegraServices.Mercado.Innapsis
{
    public class SvcInnapsisPayroll 
    {
        

        public ResponsePayroll SendPayrollByEmployee(string urlElectronicPayroll,string xmlbody, string headerToken)
        {
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;


            var request = (HttpWebRequest)WebRequest.Create(urlElectronicPayroll);

            byte[] bytes;
            bytes = System.Text.Encoding.ASCII.GetBytes(xmlbody);
            request.Method = "POST";
            request.Headers["x-functions-key"] = headerToken;

            request.ContentType = "application/xml";
            request.ContentLength = xmlbody.Length;


            //using (var webRequest = request.GetRequestStream())
            //{
            //    using (var requestStream = new StreamWriter(webRequest, System.Text.Encoding.ASCII))
            //    {
            //        requestStream.Write(xmlbody);
            //    }
            //}


        

            //using (var webResponse = (HttpWebResponse)request.GetResponse())
            //{
            //    using (var responseStream = webResponse.GetResponseStream())
            //    {
            //        using (var sr = new StreamReader(responseStream))
            //        {
            //            result = sr.ReadToEnd();
            //        }
            //    }
            //}

            var result = "";



            System.IO.Stream requestStream = request.GetRequestStream();
            requestStream.Write(bytes, 0, bytes.Length);

            try
            {
                var oHttpResponse = (HttpWebResponse)request.GetResponse();
                using (var oStreamReader = new StreamReader(oHttpResponse.GetResponseStream()))
                {
                    result = oStreamReader.ReadToEnd();
                }
            }
            catch ( Exception ex)
            {

                throw;
            }

            


            ResponsePayroll response = JsonConvert.DeserializeObject<ResponsePayroll>(result);
            response.jsonresponse = result;
            return response;

        }

    }
}
