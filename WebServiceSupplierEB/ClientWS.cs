using LogAuditoria;
using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Net;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using WebServiceSupplierEB.FEGenerarCufe;

namespace WebServiceSupplierEB
{
    public class ClientWS
    {

        private WS_FECARGARService resClient;
        private PdfClient.WS_FEACTUALIZARDOCELECTService pdfclient; 
        private clsLog logSave;
        private WS_FECARGARResponse responseResolution;

        private FEGenerarCufe.WS_FEGENERARService resclientCUFE;
        private FEGenerarCufe.WS_FEGENERARResponse responseCUFE;
        private string errorDescriptionRes;
        private string _clearCufe;

        private PSClient.CK_CLIENTE _psPeopleS;
        private PSClient.CK_CUSTCONREQ_WS_TypeShape _psReqItem;
        public WS_FECARGARResponse ResponseResolution
        {
            get
            {
                return responseResolution;
            }

            set
            {
                responseResolution = value;
            }
        }

        public string ErrorDescriptionRes
        {
            get
            {
                return errorDescriptionRes;
            }

            set
            {
                errorDescriptionRes = value;
            }
        }

        public WS_FEGENERARResponse ResponseCUFE
        {
            get
            {
                return responseCUFE;
            }

            set
            {
                responseCUFE = value;
            }
        }

        public string ClearCufe { get => _clearCufe; set => _clearCufe = value; }

        public ClientWS()
        {
            resClient = new WS_FECARGARService();
            pdfclient = new PdfClient.WS_FEACTUALIZARDOCELECTService();
            resclientCUFE = new FEGenerarCufe.WS_FEGENERARService();
            _psPeopleS = new PSClient.CK_CLIENTE();
            _psPeopleS.Url = getUrlWS(10, true);
            resclientCUFE.Url = getUrlWS(2, true);
            pdfclient.Url = getUrlWS(11, true);
            //zipcode_client = new ZipCodeWS.CK_CLIENTE();
            //clientZipCode.Endpoint.Address = new System.ServiceModel.EndpointAddress(getUrlWS(4, true));


        }



        public bool CreateResolutionWS(string numRes, string prefix, string rani, string ranfi, string dateSince, string dateTo, string tecnicpass, int oiriginid, int phase, Boolean contingencia)
        {
            string xmlRequest = "";
            string xmlResponse = "";
            try
            {
                bool state = false;
                resClient.Url = getUrlWS(oiriginid, true);
                WS_FECARGAR cargar = new WS_FECARGAR();

                msgDataType data = new msgDataType();

                ResponseResolution = new WS_FECARGARResponse();
                DateTime datereq = new DateTime();
                DateTime dateres = new DateTime();

                data.numeAprobacion = numRes;
                data.prefijo = prefix;
                data.claveContenido = tecnicpass;
                data.fechaAprobacion = dateSince;
                data.fechaLimite = dateTo;
                data.folioInicial = rani;
                data.folioFinal = ranfi;
                if (phase == 2 && contingencia)
                    data.tipoComprobante = "20";
                else
                    data.tipoComprobante = "1";
                data.Origen = "Finance";
                cargar.msgData = data;
                xmlRequest = convertToXml<WS_FECARGAR>(cargar);

                datereq = DateTime.Now;

                ResponseResolution = resClient.WS_FECARGAR(cargar);
                dateres = DateTime.Now;
                xmlResponse = convertToXml<WS_FECARGARResponse>(ResponseResolution);
                state = validateState(ResponseResolution);

                saveLogWS(oiriginid, xmlRequest, xmlResponse, datereq, dateres, state, numRes);
                return state;
            }
            catch (Exception ex)
            {
                saveLogWS(oiriginid, xmlRequest, xmlResponse, DateTime.Now, DateTime.Now, false, numRes);
                throw new Exception("Error Consumiendo Web Service de Resolución: " + ex.Message);
            }
        }

        public string getUrlWS(int oiriginid, bool ishttp)
        {
            clsLog log = new clsLog();
            string res = "";
            log.UdlFileName = "BackOffice.udl";
            res = log.getUrl(oiriginid, ishttp);
            return res;

        }

        public string CreateCUFEWS(string numFactura, string fechFactura, string valFactura, string codImpuesto1, string valImpuesto1, string codImpuesto2, string valImpuesto2, string codImpuesto3, string valImpuesto3, string valImpuesto, string tipAquiriente, string numAdquiriente, string claTecnica, int Tipo)
        {
            try
            {
                string xmlRequest = "";
                string xmlResponse = "";

                DateTime DateReq = DateTime.Now;
                FEGenerarCufe.WS_FEGENERAR cargar = new FEGenerarCufe.WS_FEGENERAR();
                FEGenerarCufe.msgDataType data = new FEGenerarCufe.msgDataType();
                ResponseCUFE = new FEGenerarCufe.WS_FEGENERARResponse();
                data.numFactura = numFactura;
                data.fechFactura = fechFactura;
                data.valFactura = valFactura;
                data.codImpuesto1 = codImpuesto1;
                data.valImpuesto1 = valImpuesto1;
                data.codImpuesto2 = codImpuesto2;
                data.valImpuesto2 = valImpuesto2;
                data.codImpuesto3 = codImpuesto3;
                data.valImpuesto3 = valImpuesto3;
                data.valImpuesto = valImpuesto;
                data.tipAquiriente = tipAquiriente;
                data.numAdquiriente = numAdquiriente;
                data.claTecnica = claTecnica;
                cargar.msgData = data;
                xmlRequest = convertToXml<WS_FEGENERAR>(cargar);

                ResponseCUFE = resclientCUFE.WS_FEGENERAR(cargar);
                xmlResponse = convertToXml<WS_FEGENERARResponse>(ResponseCUFE);
                DateTime DateRes = DateTime.Now;
                LogAuditoria.clsLog Log = new LogAuditoria.clsLog();


                if (ResponseCUFE.msgDataRs != null && ResponseCUFE.msgDataRs.retornoCUFE != null)
                {
                    bool a;

                    Log.UdlFileName = "BackOffice.udl";
                    if (!data.numFactura.Equals("Dummy001"))
                        a = Log.SaveLogEB(Tipo, xmlRequest, xmlResponse, DateReq, DateRes, true, numFactura);
                    return ResponseCUFE.msgDataRs.retornoCUFE.valorCUFE;
                }
                else

                {
                    Log.UdlFileName = "BackOffice.udl";
                    Log.SaveLogEB(Tipo, xmlRequest, xmlResponse, DateReq, DateRes, false, numFactura);
                    throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + ResponseCUFE.msgDataRs.respuesta.mensaje);

                }
            }
            catch (Exception ex)
            {

                throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + ex.Message);
            }
        }

        #region CJaramillo
        /// <summary>
        /// Peticion para comprobar la respuesta del servicio
        /// </summary>
        public void DummyWSPetition()
        {
            //try
            //{
            //    FEGenerarCufe.WS_FEGENERAR msgRequest = new FEGenerarCufe.WS_FEGENERAR();
            //    ResponseCUFE = resclientCUFE.WS_FEGENERAR(msgRequest);

            //}
            //catch (Exception ex)
            //{


            //    throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + ex.Message);


            //}
        }
        /// <summary>
        /// Realiza el consumo de la facturacion electronica teniendo en cuenta el XML de la factura
        /// </summary>
        /// <param name="dsXML"></param>
        /// <param name="Tipo"></param>
        /// <returns></returns>
        public string CreateCUFEWS(string numberInvoice, XmlDocument xmlInvoice, int Tipo, int timeOut, bool alkosto = false, int phase = 1)
        {
            Boolean excepcionEnviada = false;
            LogAuditoria.clsLog Log = new LogAuditoria.clsLog();
            string xmlRequest = "";
            string xmlResponse = "";
            DateTime DateReq = DateTime.Now;
            try
            {
                FEGenerarCufe.WS_FEGENERAR msgRequest = new FEGenerarCufe.WS_FEGENERAR();
                ResponseCUFE = new FEGenerarCufe.WS_FEGENERARResponse();

                
                //Obtenemos el objeto de acuerdo al XML
                msgRequest = (FEGenerarCufe.WS_FEGENERAR)convertXmlToObject(xmlInvoice.InnerXml, typeof(FEGenerarCufe.WS_FEGENERAR));
                //Obtenemos el XML resultado del objeto
                xmlRequest = convertToXml<WS_FEGENERAR>(msgRequest);
                //Asignamos time out de la operacion CJaramillo [EB]
                resclientCUFE.Timeout = timeOut * 1000;
                //Consumimos el servicio 
                ResponseCUFE = resclientCUFE.WS_FEGENERAR(msgRequest);
                //Obtenemos el XML de repuesta
                xmlResponse = convertToXml<WS_FEGENERARResponse>(ResponseCUFE);
                DateTime DateRes = DateTime.Now;



                if (ResponseCUFE.msgDataRs != null && ResponseCUFE.msgDataRs.retornoCUFE != null)
                {
                    Log.UdlFileName = "BackOffice.udl";
                    if (!numberInvoice.Equals("0"))
                        Log.SaveLogEB(Tipo, xmlRequest, xmlResponse, DateReq, DateRes, true, numberInvoice, true, ResponseCUFE.msgDataRs.retornoXML.valorXML, ResponseCUFE.msgDataRs.retornoXML.valorFirmaXML);
                    if (alkosto && phase == 2)
                    {
                        _clearCufe = getClearCufe(ResponseCUFE.msgDataRs);
                    }
                    return ResponseCUFE.msgDataRs.retornoCUFE.valorCUFE;
                }
                else
                {
                    excepcionEnviada = true;
                    Log.UdlFileName = "BackOffice.udl";
                    if (!numberInvoice.Equals("0"))
                        Log.SaveLogEB(Tipo, xmlRequest, xmlResponse, DateReq, DateRes, false, numberInvoice, false, "", "");
                    throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + ResponseCUFE.msgDataRs.respuesta.mensaje);

                }
            }
            catch (Exception ex)
            {
                Log.UdlFileName = "BackOffice.udl";
                if (!excepcionEnviada)
                    Log.SaveLogEB(Tipo, xmlRequest, ex.Message, DateReq, DateTime.Now, false, numberInvoice, false, "", "");
                throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + ex.Message);
            }
        }

        public Boolean SendGraphicRepresentation( DataSet dsData, byte[] archivo,int type)
        {
            try
            {
                Boolean response = false;
                if (dsData!=null && dsData.Tables[0]!=null && dsData.Tables[0].Rows.Count > 0)
                {

                
                    string origen = dsData.Tables[0].Rows[0]["Origen"].ToString();
                    string tipoDocumento = dsData.Tables[0].Rows[0]["TipoDocumento"].ToString();
                    string numeroDocumento = dsData.Tables[0].Rows[0]["NumeroDocumento"].ToString();
                    string nitEmpresa = dsData.Tables[0].Rows[0]["NitEmpresa"].ToString();
                    string prefix = dsData.Tables[0].Rows[0]["Prefix"].ToString();

                    //ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    DateTime DateReq = DateTime.Now;
                    PdfClient.WS_FEACTUALIZARDOCELECTService svcPDF = new PdfClient.WS_FEACTUALIZARDOCELECTService();
                    PdfClient.WS_FEACTUALIZARDOCELECT msgRequest = new PdfClient.WS_FEACTUALIZARDOCELECT();

                    msgRequest.msgData = new PdfClient.msgDataType();

                    msgRequest.msgData.NitEmpresa = nitEmpresa;
                    msgRequest.msgData.NumFactura = numeroDocumento;
                    msgRequest.msgData.Origen = origen;
                    msgRequest.msgData.PDFFac = Convert.ToBase64String(archivo);
                    msgRequest.msgData.Prefijo = prefix;
                    msgRequest.msgData.TipoComprobante = tipoDocumento;

                    string xmlRequest = convertToXml<PdfClient.WS_FEACTUALIZARDOCELECT>(msgRequest);


                    PdfClient.WS_FEACTUALIZARDOCELECTResponse msgResponse = svcPDF.WS_FEACTUALIZARDOCELECT(msgRequest);

                    string xmlResponse = convertToXml<PdfClient.WS_FEACTUALIZARDOCELECTResponse>(msgResponse);
                    DateTime DateRes = DateTime.Now;
                    LogAuditoria.clsLog Log = new LogAuditoria.clsLog();

                    if (msgResponse != null && msgResponse.msgDataRs.result.codigo.Equals("true"))
                    {
                        Log.UdlFileName = "BackOffice.udl";
                        Log.SaveLogEB(type, xmlRequest, xmlResponse, DateReq, DateRes, true, prefix + numeroDocumento, true, "", "");
                        response= true;
                    }
                    else
                    {
                        Log.UdlFileName = "BackOffice.udl";
                        Log.SaveLogEB(type, xmlRequest, xmlResponse, DateReq, DateRes, false, prefix + numeroDocumento, false, "", "");
                        throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + msgResponse.msgDataRs.result.codigo + " "+ msgResponse.msgDataRs.result.descripcion);

                    }
                }

                return response;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public String GetAddressZipCode(string documentNumber, string currentAddress, string stateAddress, int Originid, ref int stateid)
        {
            String ZipCodeMun = "";
            BasicTables.clsBasicTable BasicT = new BasicTables.clsBasicTable();
            BasicT.UdlFileName = "BackOffice.udl";
            DataSet dsdatos = new DataSet();
            dsdatos = BasicT.GetDaneCode(stateAddress);

            if (dsdatos != null)
                if (dsdatos.Tables.Count > 0)
                    if (dsdatos.Tables[0].Rows.Count > 0)
                        ZipCodeMun = dsdatos.Tables[0].Rows[0]["ZipCode"].ToString();


            String PSAddress = "";
            string ZipCode = "";
            string xmlRequest = "";
            string xmlResponse = "";
            LogAuditoria.clsLog Log = new LogAuditoria.clsLog();
            DateTime DateReq = DateTime.Now;
            DateTime DateRes;
            try
            {

              
                _psReqItem = new PSClient.CK_CUSTCONREQ_WS_TypeShape();

                _psReqItem.MsgData = new PSClient.Transaction_TypeShape4[1];
                _psReqItem.MsgData[0] = new PSClient.Transaction_TypeShape4();

                _psReqItem.MsgData[0].CK_ROOT_WS = new PSClient.CK_ROOT_WSMsgDataRecord_TypeShape2();

                PSClient.CK_CUSTCONREQWSMsgDataRecord_TypeShape obj = new PSClient.CK_CUSTCONREQWSMsgDataRecord_TypeShape();
                PSClient.SETID_TypeShape2 setid = new PSClient.SETID_TypeShape2();
                setid.Value = "ALKOS";
                setid.IsChanged = "?";

                PSClient.CUST_ID_TypeShape3 customer = new PSClient.CUST_ID_TypeShape3();
                customer.Value = documentNumber;
                customer.IsChanged = "?";


                obj.CUST_ID = customer;
                obj.SETID = setid;



                _psReqItem.MsgData[0].CK_ROOT_WS.CK_CUSTCONREQWS = new PSClient.CK_CUSTCONREQWSMsgDataRecord_TypeShape[1];

                _psReqItem.MsgData[0].CK_ROOT_WS.CK_CUSTCONREQWS[0] = new PSClient.CK_CUSTCONREQWSMsgDataRecord_TypeShape();
                _psReqItem.MsgData[0].CK_ROOT_WS.CK_CUSTCONREQWS[0] = obj;


                PSClient.CK_CUSTCONRES_WS_TypeShape response = new PSClient.CK_CUSTCONRES_WS_TypeShape();

                xmlRequest = convertToXml<PSClient.CK_CUSTCONREQ_WS_TypeShape>(_psReqItem);
                response = _psPeopleS.WS_CLIENTECONSULTA(_psReqItem);
                xmlResponse = convertToXml<PSClient.CK_CUSTCONRES_WS_TypeShape>(response);

                               DateRes = DateTime.Now;

                Log.UdlFileName = "BackOffice.udl";
                Log.SaveLogEB(Originid, xmlRequest, xmlResponse, DateReq, DateRes, true, "");
                if (response.MsgData[0].CK_ROOT_WS.CK_CUSTCONRESWS != null)
                {
                    PSAddress = response.MsgData[0].CK_ROOT_WS.CK_CUSTCONRESWS[0].CK_CUSTADDR_WS[0].ADDRESS1.Value.ToString();

                    //if (PSAddress.ToUpper() == currentAddress.ToUpper() && response.MsgData[0].CK_ROOT_WS.CK_CUSTCONRESWS[0].CK_CUSTADDR_WS[0].CK_POSTAL.Value != null)
                    //{
                    //    stateid = 1;
                    //    //ZipCode = response.MsgData[0].CK_ROOT_WS.CK_CUSTCONRESWS[0].CK_CUSTADDR_WS[0].CK_POSTAL.Value.ToString();
                    //}
                    //else
                    //{
                    //    stateid = 2;
                    //    ZipCode = getZipCodeFromGeo(ZipCodeMun, currentAddress);
                    //}
                }
                else
                {
                    stateid = 2;
                    ZipCode = getZipCodeFromGeo(ZipCodeMun, currentAddress);
                }
               
            }
            catch (Exception ex)
            {
                DateRes = DateTime.Now;
                Log.UdlFileName = "BackOffice.udl";
                Log.SaveLogEB(Originid, xmlRequest, xmlResponse, DateReq, DateRes, false, "");
                throw new Exception("Error Consumiendo el Microservicio para obtener el código POSTAL: " + ex.Message);
            }

            return ZipCode;

        }

        public void CreateClientPs(XmlDocument xmlreq, int timeOut, string identificationnumber)
        {
            LogAuditoria.clsLog Log = new LogAuditoria.clsLog();
            string xmlRequest = "";
            string xmlResponse = "";
            DateTime DateReq = DateTime.Now;
           


            try
            {
                PSClient.CK_CUSTCREAREQ_WS_TypeShape request = new PSClient.CK_CUSTCREAREQ_WS_TypeShape();
                PSClient.CK_CUSTCREARES_WS_TypeShape response = new PSClient.CK_CUSTCREARES_WS_TypeShape();



                request = (PSClient.CK_CUSTCREAREQ_WS_TypeShape)convertXmlToObject(xmlreq.InnerXml, typeof(PSClient.CK_CUSTCREAREQ_WS_TypeShape));
                xmlRequest = convertToXml<PSClient.CK_CUSTCREAREQ_WS_TypeShape>(request);



                _psPeopleS.Timeout = timeOut * 1000;



                response = _psPeopleS.WS_CLIENTECREACION(request);



                xmlResponse = convertToXml<PSClient.CK_CUSTCREARES_WS_TypeShape>(response);


                Log.UdlFileName = "BackOffice.udl";
                Log.SaveLogEB(10, xmlRequest, xmlResponse, DateReq, DateTime.Now, true, identificationnumber, false, "", "");
            }
            catch (Exception ex)
            {
                Log.UdlFileName = "BackOffice.udl";
                Log.SaveLogEB(10, xmlRequest, ex.Message, DateReq, DateTime.Now, false, identificationnumber, false, "", "");
            }


        }
        private string getZipCodeFromGeo(string ZipCodeMun,string currentAddress)
        {
            LogAuditoria.clsLog Log = new LogAuditoria.clsLog();
            string xmlRequest = "";
            string xmlResponse = "";
            DateTime DateReq = DateTime.Now;
            DateTime DateRes;
            string zipC = "";
            GeoR.wsSitidata _WSSitiData = new GeoR.wsSitidata();
            _WSSitiData.Url = getUrlWS(11, true);
            string userGeo = ConfigurationManager.AppSettings["userGeo"].ToString();
            string pwdGeo = ConfigurationManager.AppSettings["userGeo"];
            string origenGeo = ConfigurationManager.AppSettings["origenGeo"];

            string resGEO;
             xmlRequest = "<wss:geocoder><address>" + currentAddress + "</address><source>" + ZipCodeMun  + "</source><user>" + userGeo+ "</user><password>" + pwdGeo +"</password><origen>" + origenGeo+"</origen ></wss:geocoder>";

            resGEO = _WSSitiData.geocoder(currentAddress, ZipCodeMun, userGeo, pwdGeo, origenGeo).ToString();
            
            XmlDocument xm = new XmlDocument();
            xm.LoadXml(string.Format("<root>{0}</root>", resGEO));
            DateRes = DateTime.Now;
            xmlResponse =  xm.InnerXml;
            xmlRequest = "<root>" + xmlRequest.Replace("wss","").Replace(":","") + "</root>";
            foreach (XElement appset in ConvertToXDocument(xm).Descendants("root").Descendants("row").Elements())
            {
                if (appset.Name.ToString() == "zonapostal")
                {
                    zipC = appset.Value.ToString();
                }
            }
            if (String.IsNullOrEmpty(zipC))
            {
                zipC = ZipCodeMun;
            }
            Log.UdlFileName = "BackOffice.udl";
            Log.SaveLogEB(11, xmlRequest, xmlResponse, DateReq, DateRes, false, "");
            return zipC;
        }


        public static XDocument ConvertToXDocument(XmlDocument input)
        {
            using (var reader = new XmlNodeReader(input))
            {
                reader.MoveToContent();
                return XDocument.Load(reader);
            }
        }



        public string callws(string uri, string soapOperation, string xmlRequestText)
        {
            string xmlResponseText = "";

            HttpWebRequest httpRequest = (HttpWebRequest)WebRequest.Create(uri);
            httpRequest.Headers.Add("SOAPAction", soapOperation);
            httpRequest.ContentType = "text/xml;charset=utf-8";
            httpRequest.Method = "POST";

            XmlDocument xmlRequestDocument = new XmlDocument();
            xmlRequestDocument.LoadXml(xmlRequestText);

            using (Stream stream = httpRequest.GetRequestStream())
            {
                xmlRequestDocument.Save(stream);
            }

            using (WebResponse response = httpRequest.GetResponse())
            {
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    xmlResponseText = reader.ReadToEnd();
                }
            }

            return xmlResponseText;
        }



        private string getClearCufe(FEGenerarCufe.msgDataRsType msgDataRs)
        {
            string clcufe = "";
            clcufe = ResponseCUFE.msgDataRs.retornoCUFE.cadena;
            return clcufe;
        }
        #endregion


        public string CreateCUFEDummyWSTest()
        {
            //try
            //{
            //    string xmlRequest = "";
            //    string xmlResponse = "";

            //    DateTime DateReq = DateTime.Now;
            //    FEGenerarCufe.WS_FEGENERAR cargar = new FEGenerarCufe.WS_FEGENERAR();
            //    FEGenerarCufe.msgDataType data = new FEGenerarCufe.msgDataType();
            //    ResponseCUFE = new FEGenerarCufe.WS_FEGENERARResponse();
            //    data.numFactura = "DBF100";
            //    data.fechFactura = "20180718111941";
            //    data.valFactura = "150.00";
            //    data.codImpuesto1 = "01";
            //    data.valImpuesto1 = "0.00";
            //    data.codImpuesto2 = "02";
            //    data.valImpuesto2 = "0.00";
            //    data.codImpuesto3 = "03";
            //    data.valImpuesto3 = "0.00";
            //    data.valImpuesto = "0.00";
            //    data.tipAquiriente = "13";
            //    data.numAdquiriente = "80213210";
            //    data.claTecnica = "NA";
            //    cargar.msgData = data;
            //    xmlRequest = convertToXml<WS_FEGENERAR>(cargar);
            //    ResponseCUFE = resclientCUFE.WS_FEGENERAR(cargar);
            //    xmlResponse = convertToXml<WS_FEGENERARResponse>(ResponseCUFE);




            //    if (ResponseCUFE.msgDataRs != null && ResponseCUFE.msgDataRs.retornoCUFE != null)
            //    {
            //        return ResponseCUFE.msgDataRs.retornoCUFE.valorCUFE;
            //    }
            //    else

            //    {
            //        throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + ResponseCUFE.msgDataRs.respuesta.mensaje);
            //    }
            //}
            //catch (Exception ex)
            //{


            //    throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + ex.Message);


            //}
            return "";
        }

        private void saveLogWS(int oiriginid, string xmlRequest, string xmlResponse, DateTime datereq, DateTime dateres, bool state, string numberResolution)
        {
            try
            {


                logSave = new clsLog();
                logSave.UdlFileName = "BackOffice.udl";
                logSave.SaveLogEB(oiriginid, xmlRequest, xmlResponse, datereq, dateres, state, numberResolution);
            }
            catch (Exception ex)
            {
                throw new Exception("Error guardando Log: " + ex.Message);
            }
        }

        private bool validateState(WS_FECARGARResponse responseResolution)
        {
            bool result = false;
            if (responseResolution.msgDataRs != null && responseResolution.msgDataRs.cargarResult != null && responseResolution.msgDataRs.cargarResult.valor.Equals("true"))
            {
                result = true;
            }
            else if (responseResolution.msgDataRs != null && responseResolution.msgDataRs.error != null)
            {
                errorDescriptionRes = responseResolution.msgDataRs.error.descripcion;
                result = false;
            }
            return result;
        }


        private bool validateStateCUFE(WS_FEGENERARResponse responseCUFE)
        {
            bool result = false;
            if (responseCUFE.msgDataRs != null && responseCUFE.msgDataRs.retornoCUFE != null)
            {
                result = true;
            }
            return result;
        }


        private string convertToXml<T>(object request)
        {

            XmlSerializer serializer = new XmlSerializer(typeof(T));
            StringWriter writer = new StringWriter();
            serializer.Serialize(writer, request);
            return writer.ToString();
        }
        /// <summary>
        /// Convierte un archivo XML a un objeto
        /// </summary>
        /// <param name="xml"></param>
        /// <param name="objectType"></param>
        /// <returns></returns>
        private Object convertXmlToObject(string xml, Type objectType)
        {
            StringReader strReader = null;
            XmlSerializer serializer = null;
            XmlTextReader xmlReader = null;
            Object obj = null;


            try
            {
                strReader = new StringReader(xml);
                serializer = new XmlSerializer(objectType);
                xmlReader = new XmlTextReader(strReader);
                obj = serializer.Deserialize(xmlReader);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (xmlReader != null)
                {
                    xmlReader.Close();
                }
                if (strReader != null)
                {
                    strReader.Close();
                }
            }
            return obj;
        }

        public void testConnection(string url, int origid)
        {
            DateTime datereq = new DateTime();
            datereq = DateTime.Now;
            try
            {

                HttpWebRequest rq = (HttpWebRequest)WebRequest.Create(url);
                using (HttpWebResponse response = (HttpWebResponse)rq.GetResponse())
                {
                    if (response.StatusCode != HttpStatusCode.OK)
                        throw new Exception("No se cuenta con acceso al microservicio. A la siguiente url: " + url);
                }
            }
            catch (Exception ex)
            {
                logSave = new clsLog();
                logSave.UdlFileName = "BackOffice.udl";
                logSave.SaveLogEB(origid, "", convertToXml<string>(ex.Message), datereq, DateTime.Now, false, "");
                throw new Exception("Error con la conexión al servicio: " + url, ex);
            }
        }





    }
}
