using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.VisualBasic;
using System.Data;

namespace IntegraGlobalVars
{
    public static class Globals
    {
        //Guarda el UDL de conexión a la base de datos de backoffice
        public static string gstrBackOfficeUDLName = "BackOffice.udl";
        //Guarda el UDL de conexión a la base de datos de autenticación
        public static string gstrAutheticationUDLName = "AutConnection.udl";
        //Guarda el ID de la sucursal a la que pertenece el usuario
        public static int gintTravelAgencyBranchID;
        //Nombre de la sucursal
        public static string gstrTravelAgencyBranchName;
        //Nombre de la Agencia
        public static string gstrtravelAgencyName;
        //Guarda el Id de la agencia a la que pertenece el usuario
        public static int gintTravelAgencyID;
        //Guarda el Id del Grupo al que pertenece la Agencia
        public static int gintGroupID;
        //Guarda el Nombre del Grupo
        public static string gstrGroupName;
        //Guarda el ID de la compañia contable a la que pertenece el usuario
        public static int gintCompanyID;
        //Guarda Login del usuario
        public static string gstrUsuario;
        //Guarda clave del usuario
        public static string gstrClave;
        //Guarda ID del usuario
        public static int gintUserCode;
        //Guardo codigo de Aplicacion para el logout
        public static int gintAppCode;
        //Coleción de permisos del usuario autenticado
        public static Collection gcolPermission;
        //Coleción de sucursales a la que tiene aceso
        public static Collection gcolTravelAgencyBranches;
        // Usuario del UDL
        public static string gstrDBUser;
        // Password del UDL
        public static string gstrDBPassword;
        // Nombre de la Base de Datos
        public static string gstrDBName;
        // Nombre del servidor
        public static string gstrDBServerName;
        // Numero de Decimales 
        public static int gintDecimalPrecision;

        // Numero de Decimales
        public static int gintFeeDecimalPrecision;

        public static bool gbolFee;

        public static int gintActiveFuncionalityLog;

        public static DateTime? gdateDataQualityDate;

        public static int Inactivity;

        //public static int lostFocusTime;
        public static object _lostFoclusTime;
        // Maneja FE

        public static Boolean MhandledEB;
        // No es Agencia

        public static Boolean MIsService;
    }
}
