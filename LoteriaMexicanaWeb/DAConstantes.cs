using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

//[Serializable]
//public struct KeyValuePair<K, V>
//{
//    public K Key { get; set; }
//    public V Value { get; set; }
//}

public enum DATipoImpresion
{
    Compartida = 1,
    Completa = 0
}

//public enum Databases
//{
//	Adm,
//	Newsroom,
//	Safo,
//	Graphikmail,
//	Core,
//	Monitorpe,
//	Agenda
//}

public enum TipoAfectacionBd
{
    Borrar = 1,
    Consultar = 2,
    Guardar = 3,
    Modificar = 4
}

//public enum Plazas
//{
//	Editora = 1,
//	Reforma = 2,
//	Mural = 4
//}

//public enum Dominio
//{
//    Editora = 0,
//    Reforma = 1,
//    Mural = 2
//}

public class DAConstantes
{
    public static string VirtualPath
    {
        get
        {
            return DAUtileriasSistema.GetAppSettingValue("virtualPath");
        }
    }

    public static string CurrentUser
    {
        get
        {
            return System.Security.Principal.WindowsIdentity.GetCurrent().Name;
        }
    }
}

public class DADatabases
{
    /*
		<add key="databaseNewsroom" value="newsRoom" />
		<add key="databaseAgenda" value="agenda" />
		<add key="databaseAdm" value="adm"/>
		<add key="databaseCore" value="core"/>
		<add key="databaseSafo" value="safo"/>
		<add key="databaseMonitorpe" value="monitorpe"/>
	 */
    public static string Newsroom
    {
        get
        {
            return DAUtileriasSistema.GetAppSettingValue("databaseNewsroom");
        }
    }

    public static string Agenda
    {
        get
        {
            return DAUtileriasSistema.GetAppSettingValue("databaseAgenda");
        }
    }

    public static string Adm
    {
        get
        {
            return DAUtileriasSistema.GetAppSettingValue("databaseAdm");
        }
    }

    public static string Core
    {
        get
        {
            return DAUtileriasSistema.GetAppSettingValue("databaseCore");
        }
    }

    public static string Safo
    {
        get
        {
            return DAUtileriasSistema.GetAppSettingValue("databaseSafo");
        }
    }

    public static string MonitorPe
    {
        get
        {
            return DAUtileriasSistema.GetAppSettingValue("databaseMonitorPe");
        }
    }
}

[System.AttributeUsage(AttributeTargets.Property)]
public class DAAttributes : System.Attribute
{
    [Obsolete]
    public bool IsCustomType { get; set; }

    public bool IsSqlParameter { get; set; }
    public string SqlParameterName { get; set; }
    public string SqlColumnName { get; set; }

    public bool ForADM { get; set; }
    public bool ForSAFO { get; set; }
    public bool ForMONITORPE { get; set; }
    public bool ForNEWSROOM { get; set; }
    public bool ForGRAPHIKMAIL { get; set; }
    public bool ForCORE { get; set; }
    public bool ForAGENDA { get; set; }
}

[System.AttributeUsage(AttributeTargets.Property)]
public class DACustomSqlNames : System.Attribute
{
    public string InADM { get; set; }
    public string InSAFO { get; set; }
    public string InMONITORPE { get; set; }
    public string InNEWSROOM { get; set; }
    public string InGRAPHIKMAIL { get; set; }
    public string InCORE { get; set; }
    public string InAGENDA { get; set; }
}




