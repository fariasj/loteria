using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

public class CartaPocito
{
    public List<Pocito> Pocitos { get; set; }

    public DATipoImpresion TipoImpresion { get; set; }
    public int TipoImagen { get; set; }

    public CartaPocito()
    {
        Pocitos = new List<Pocito>(5);
    }
}

public class CartaTradicional
{
    public List<Imagen> Fila { get; set; }
    public List<Imagen> Columna { get; set; }

    public Imagen[,] Imagenes { get; set; }
    public bool IncluyeDobles { get; set; }
    public int TipoImagen { get; set; }

    public CartaTradicional(int filas, int columnas)
    {
        Fila = new List<Imagen>();
        Columna = new List<Imagen>();

        Imagenes = new Imagen[filas, columnas];
    }

    public string Imprimir(int numeroCarta, int totalCartas)
    {
        string html = "<table class=\"tradicional\">";
        var columnas = Imagenes.GetLength(1);

        html += "<tr><td class=\"leyenda\" colspan=\"" + columnas + "\"><b>Carta " + numeroCarta + " de " + totalCartas + "</b>[Para la PrintCetZa]</td></tr>";

        for (int i = 0; i < Imagenes.GetLength(0); i++) //fila
        {
            html += "<tr>";

            for (int y = 0; y < Imagenes.GetLength(1); y++)
            {
                var x = Imagenes[i, y];
                html += "<td>" + "<img src=\"Imagenes/" + x.Id + ".jpg\"/>" + "</td>";
            }

            html += "</tr>";
        }

        return html + "</table>";
    }

}
