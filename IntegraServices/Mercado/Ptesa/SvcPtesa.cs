using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using Newtonsoft.Json;

namespace IntegraServices.Mercado
{
    public class SvcPtesa:SvcElectronicBilling
    {
        public SvcPtesa(string urlElectronicBilling,int timeOutCufe,int timeOutGeneral)
        {
            //Setting TLS 1.2 protocol
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            this.UrlElectronicBilling = urlElectronicBilling;
            this.TimeOutCufe = timeOutCufe;
            this.TimeOutGeneral = timeOutGeneral;
        }


        public override string PostDocumentoFirma(string paramsBody)
        {
            var content = string.Empty;
            string recurso = "registrodocumento/documentofirma/";
            string url = UrlElectronicBilling + recurso;
            try
            {
                
                var request = (HttpWebRequest)WebRequest.Create(url);

                request.Method = "POST";
                request.ContentType = "application/json";
                request.ContentLength = paramsBody.Length;

                //CJaramillo [EB] Se asigna timeOut
                request.Timeout = TimeOutCufe * 1000;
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

            }catch(Exception ex)
            {
                throw ex;
            }

            return content;
        }
        public override string PostRepresentacionFirma(string paramsBody)
        {
            var content = string.Empty;
            string recurso = "registrocarga/cargarg/";
            string url = UrlElectronicBilling + recurso;
            try
            {

                var request = (HttpWebRequest)WebRequest.Create(url);

                request.Method = "POST";
                request.ContentType = "application/json";
                request.ContentLength = paramsBody.Length;
                //CJaramillo [EB] Se asigna timeOut
                request.Timeout = TimeOutGeneral  * 1000;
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
            Boolean status = false;
            var content = string.Empty;
            string recurso = "registrodocumento/documentofirma/";
            string url = UrlElectronicBilling + recurso;
            IntegraTypes.Mercado.ElectronicBillingFirm objDocumentoFirma = new IntegraTypes.Mercado.ElectronicBillingFirm();
            try
            {
                
                string requestBody = JsonConvert.SerializeObject(objDocumentoFirma);
                
                var request = (HttpWebRequest)WebRequest.Create(url);

                request.Method = "POST";
                request.ContentType = "application/json";
                request.ContentLength = requestBody.Length;

                //CJaramillo [EB] Se asigna timeOut
                request.Timeout = TimeOutGeneral  * 1000;

                using (var webRequest = request.GetRequestStream())
                {
                    using (var requestStream = new StreamWriter(webRequest, System.Text.Encoding.ASCII))
                    {
                        requestStream.Write(requestBody);
                    }
                }

                var webResponse = (HttpWebResponse)request.GetResponse();
                if (webResponse.StatusCode == HttpStatusCode.OK || webResponse.StatusCode == HttpStatusCode.Created)
                    status = true;
                else
                    status = false;
                // Releases the resources of the response.
                webResponse.Close();


            }
            catch (WebException e)
            {
                throw new Exception("Error de estado de la pagina - " + e.Status.ToString());
            }
            catch (Exception e)
            {
                Console.WriteLine("Error revisando estado de la pagina - " + e.Message);
            }
            return status;
           
        }

        public override string PostStates(string paramsBody)
        {
            var content = string.Empty;
            string recurso = "estado/consultar/";
            string url = UrlElectronicBilling + recurso;
            try
            {

                var request = (HttpWebRequest)WebRequest.Create(url);

                request.Method = "POST";
                request.ContentType = "application/json";
                request.ContentLength = paramsBody.Length;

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
    }
}