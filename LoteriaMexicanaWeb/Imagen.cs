using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;


public class Imagen
{
    [XmlAttribute]
    public int Id { get; set; }
    [XmlAttribute]
    public int Orden { get; set; }

    //public byte[] ImagenBytes { get; set; }
    [XmlAttribute]
    public string Descripcion { get; set; }
}

