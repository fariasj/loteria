using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using System.IO;

public class BarajaMazo
{
    public List<Imagen> Barajas;

    public BarajaMazo()
    {
        string xmlPath = @"C:\Users\JFARIAS\Source\Workspaces\LoteriaMexicana\LoteriaMexicaa\LoteriaMexicanaWeb\Xml\BarajaMazo.xml";
        XmlDocument xmlDoc = new XmlDocument();
        Barajas = new List<Imagen>();

        //Barajas.Add(new Imagen() { Descripcion = "Pelos", Id = 0, Orden = 0 });
        //xmlDoc = ObjectToXml(Barajas, null);

        xmlDoc.Load(xmlPath);

        var firsNode = xmlDoc.FirstChild;

        foreach (XmlNode xNode in firsNode.ChildNodes)
        {
            Barajas.Add(new Imagen()
            {
                Descripcion = xNode.Attributes["Descripcion"].Value,
                Id = int.Parse(xNode.Attributes["Id"].Value),
                Orden = int.Parse(xNode.Attributes["Orden"].Value)
            });
        }


        //Barajas = XmlToObject<List<Imagen>>(xmlDoc); //new List<Imagen>();
        Barajas = Barajas.OrderBy(a => Guid.NewGuid()).ToList();
    }

    public static T XmlToObject<T>(XmlDocument oXml)
    {
        //Assuming oXml is an XML document containing a serialized object and oType is a System.Type set to the type of the object.
        Type oType = typeof(T);
        var ser = new XmlSerializer(oType);
        object obj = null;

        using (var reader = new XmlNodeReader(oXml.DocumentElement))
        {
            obj = ser.Deserialize(reader);
        }

        return (T)obj;
    }

    public static XmlDocument ObjectToXml(object oObjeto, XmlSerializerNamespaces oNamespaces)
    {
        return ObjectToXml(oObjeto, oNamespaces, true);
    }

    public static XmlDocument ObjectToXml(object oObjeto, XmlSerializerNamespaces oNamespaces, bool omitXmlDeclaration)
    {
        XmlSerializer oSerializer = new XmlSerializer(oObjeto.GetType());
        XmlDocument oXdoc = new XmlDocument();

        if (oNamespaces == null)
        {
            oNamespaces = new XmlSerializerNamespaces();
            oNamespaces.Add("", "");
        }

        using (MemoryStream oMs = new MemoryStream())
        {
            XmlWriterSettings oStt = new XmlWriterSettings();
            oStt.Encoding = new UTF8Encoding(false, true);
            oStt.Indent = false;
            oStt.IndentChars = "\t";
            oStt.OmitXmlDeclaration = omitXmlDeclaration;
            oStt.CheckCharacters = false;

            oStt.NewLineChars = Environment.NewLine;
            oStt.ConformanceLevel = ConformanceLevel.Document;

            using (XmlWriter oXmlW = XmlTextWriter.Create(oMs, oStt))
            {
                oSerializer.Serialize(oXmlW, oObjeto, oNamespaces);
            }

            oMs.Position = 0;

            var oXml = Encoding.UTF8.GetString(oMs.ToArray(), 0, oMs.ToArray().Length);

            oXdoc.LoadXml(oXml);
        }

        return oXdoc;
    }

    public List<Imagen> ObtenerCartas(int numeroCartas)
    {
        var x = Barajas.Take(numeroCartas).ToList();

        foreach (var y in x)
        {
            Barajas.Remove(y);
        }

        return x;
    }

    public Imagen ObtenerSiguiente()
    {
        var x = Barajas.FirstOrDefault();

        Barajas.Remove(x);

        return x;
    }

    private static List<T> DesordenarLista<T>(List<T> input)
    {
        List<T> arr = input;
        List<T> arrDes = new List<T>();

        Random randNum = new Random();
        while (arr.Count > 0)
        {
            int val = randNum.Next(0, arr.Count - 1);
            arrDes.Add(arr[val]);
            arr.RemoveAt(val);
        }

        return arrDes;
    }
}

