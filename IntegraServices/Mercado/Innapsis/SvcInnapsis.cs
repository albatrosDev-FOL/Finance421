using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace IntegraServices.Mercado
{
    public class SvcInnapsis : SvcElectronicBilling
    {
        public string HeaderToken { get; set; }
        public string UrlToken { get; set; }

        public SvcInnapsis(string urlElectronicBilling, string headerToken, string urlToken, int timeOutCufe, int timeOutGeneral)
        {
            this.UrlElectronicBilling = urlElectronicBilling;
            this.HeaderToken = headerToken;
            this.UrlToken = urlToken;
            this.TimeOutCufe = timeOutCufe;
            this.TimeOutGeneral  = timeOutGeneral ;

        }


        public override string PostDocumentoFirma(string paramsBody)
        {
            var content = string.Empty;
            //string recurso = "registrodocumento/documentofirma/";
            string urlParams = "emision?token=" + UrlToken + "&formato=xml_integra";
            string recurso = "";
            string url = UrlElectronicBilling + recurso + urlParams;
            try
            {
                //System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                var request = (HttpWebRequest)WebRequest.Create(url);

                request.Method = "POST";
                request.ContentType = "application/json";
                request.ContentLength = paramsBody.Length;

                if (!HeaderToken.Equals(""))
                    request.Headers["x-functions-key"] = HeaderToken;

                //CJaramillo [EB] Se asigna timeOut
                request.Timeout = TimeOutCufe  * 1000;

                using (var webRequest = request.GetRequestStream())
                {
                    using (var requestStream = new StreamWriter(webRequest, System.Text.Encoding.ASCII))
                    {
                        requestStream.Write(paramsBody);
                    }
                }

                using (var webResponse = (HttpWebResponse)request.GetResponse())
                {
                    using (var responseStream = webResponse.GetResponseStream())
                    {
                        using (var sr = new StreamReader(responseStream))
                        {
                            content = sr.ReadToEnd();
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return content;
        }
        public override string PostRepresentacionFirma(string paramsBody)
        {
            var content = string.Empty;
            //string recurso = "services/registrocarga/cargarg/";
            string urlParams = "emision?token=" + UrlToken + "&formato=pdf_integra";
            string recurso = "";
            string url = UrlElectronicBilling + recurso + urlParams;
            try
            {

                var request = (HttpWebRequest)WebRequest.Create(url);

                request.Method = "POST";
                request.ContentType = "application/json";
                request.ContentLength = paramsBody.Length;

                if (!HeaderToken.Equals(""))
                    request.Headers["x-functions-key"] = HeaderToken;

                //CJaramillo [EB] Se asigna timeOut
                request.Timeout = TimeOutGeneral * 1000;

                using (var webRequest = request.GetRequestStream())
                {
                    using (var requestStream = new StreamWriter(webRequest, System.Text.Encoding.ASCII))
                    {
                        requestStream.Write(paramsBody);
                    }
                }

                using (var webResponse = (HttpWebResponse)request.GetResponse())
                {
                    using (var responseStream = webResponse.GetResponseStream())
                    {
                        using (var sr = new StreamReader(responseStream))
                        {
                            content = sr.ReadToEnd();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return content;
        }

        public override Boolean VerifyStatusPage()
        {
            Boolean status = true;
            //string recurso = "services/registrocarga/cargarg/ervices/registrocarga/cargarg/";
            //string urlParams = "emision?formato=echo";
            //       string url = UrlElectronicBilling + recurso + urlParams;
            ////IntegraTypes.Mercado.ElectronicBillingFirm objDocumentoFirma = new IntegraTypes.Mercado.ElectronicBillingFirm();
            //try
            //{
            //    //string requestBody = JsonConvert.SerializeObject(objDocumentoFirma);
            //    System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            //    var request = (HttpWebRequest)WebRequest.Create(url);

            //    request.Method = "POST";
            //    request.ContentType = "application/json";
            //    request.ContentLength = 0;
                

            //    if (!HeaderToken.Equals(""))
            //        request.Headers["x-functions-key"] = HeaderToken;

            //    //CJaramillo [EB] Se asigna timeOut
            //    request.Timeout = TimeOutGeneral  * 1000;
            //    //using (var webRequest = request.GetRequestStream())
            //    //{
            //    //    using (var requestStream = new StreamWriter(webRequest, System.Text.Encoding.ASCII))
            //    //    {
            //    //        requestStream.Write(requestBody);
            //    //    }
            //    //}

            //    var webResponse = (HttpWebResponse)request.GetResponse();
                
            //    if (webResponse.StatusCode == HttpStatusCode.OK || webResponse.StatusCode == HttpStatusCode.Created)
            //        status = true;
            //    else
            //        status = false;
            //    // Releases the resources of the response.
            //    webResponse.Close();


            //}
            //catch (WebException e)
            //{
            //    throw new Exception("Error de estado de la pagina - " + e.Status.ToString());
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine("Error revisando estado de la pagina - " + e.Message);
            //}
            return status;
        }
        public override string PostStates(string requestBody)
        {
            var content = string.Empty;
            
            string urlParams = "emision?token=" + UrlToken + "&formato=consulta_integra";
            string recurso = "";
            string url = UrlElectronicBilling + recurso + urlParams;
            try
            {

                var request = (HttpWebRequest)WebRequest.Create(url);

                request.Method = "POST";
                request.ContentType = "application/json";
                request.ContentLength = requestBody.Length;

                if (!HeaderToken.Equals(""))
                    request.Headers["x-functions-key"] = HeaderToken;

                //CJaramillo [EB] Se asigna timeOut
                request.Timeout = TimeOutGeneral * 1000;

                using (var webRequest = request.GetRequestStream())
                {
                    using (var requestStream = new StreamWriter(webRequest, System.Text.Encoding.ASCII))
                    {
                        requestStream.Write(requestBody);
                    }
                }

                using (var webResponse = (HttpWebResponse)request.GetResponse())
                {
                    using (var responseStream = webResponse.GetResponseStream())
                    {
                        using (var sr = new StreamReader(responseStream))
                        {
                            content = sr.ReadToEnd();
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return content;
        }
    }
}
