using NReco.ImageGenerator;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Serialization;

namespace LoteriaMexicanaWeb
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

            }
        }

        private void GeneraCartasPocito2(int numeroPaquetes)
        {
            var numeroCartas = numeroPaquetes * 6;
            var xyz = 0;
            var numPaquete = 1;

            for (int i = 1; i <= numeroCartas; i++)
            {
                BarajaMazo mazo = new BarajaMazo();
                List<Pocito> pocitosPrincipal = new List<Pocito>();
                List<Pocito> pocitosColumna = new List<Pocito>();

                if (xyz == 6)
                {
                    numPaquete++;
                    xyz = 0;
                }

                xyz++;

                while (pocitosPrincipal.Count < 30)
                {
                    var imgPrincipales = mazo.ObtenerCartas(5);
                    //var imgSuperiores = mazo.ObtenerCartas(2);
                    //var imgInferiores = mazo.ObtenerCartas(2);

                    Imagen primeraSegunda = null;
                    Imagen primeraTercera = null;

                    Imagen segunda = null;
                    Imagen tercera = null;

                    for (int y = 0; y < imgPrincipales.Count; y++)
                    {
                        Pocito oPocito = new Pocito();

                        var imgPrincipal = imgPrincipales[y];

                        imgPrincipal.Orden = -1;
                        oPocito.ImpPrincipal = imgPrincipal;

                        //Segunda
                        if (tercera == null)
                        {
                            segunda = mazo.ObtenerCartas(1).FirstOrDefault();

                            segunda.Orden = 1;
                            oPocito.PSuperior = 1;

                            primeraSegunda = segunda;
                        }
                        else
                        {
                            segunda = tercera;
                            segunda.Orden = 2;

                            oPocito.PSuperior = 2;
                        }

                        if (primeraSegunda == null)
                        {
                            primeraSegunda = segunda;
                        }

                        oPocito.ImgSuperior = segunda;

                        //Tercera
                        if (y == 2 && primeraSegunda != null)
                        {
                            tercera = primeraSegunda;

                            oPocito.PInferior = primeraSegunda.Orden;
                        }
                        else
                        {
                            if (y < 4)
                            {
                                tercera = mazo.ObtenerCartas(1).FirstOrDefault();
                                tercera.Orden = 1;

                                oPocito.PInferior = 1;
                            }
                        }

                        if (y == 4)
                        {
                            tercera = primeraTercera;
                            tercera.Orden = 1;

                            oPocito.PInferior = 1;
                        }

                        oPocito.ImgInferior = tercera;

                        if (primeraTercera == null)
                        {
                            primeraTercera = tercera;
                        }

                        pocitosColumna.Add(oPocito);
                    }

                    pocitosPrincipal.AddRange(pocitosColumna);
                    pocitosColumna.Clear();
                }

                Imprimir(pocitosPrincipal, numPaquete);
            }
        }

        private void GenerarCartasPocito(int numeroCartas)
        {
            //txtNumeroCartas.Text = "";

            var cmdSql = "Insert into Paquetes (FR) Select Getdate() SELECT SCOPE_IDENTITY()";

            using (var cnx = new DAConexion())
            {
                var idPaquete = cnx.ExecuteScalar(cmdSql).Parse<int>();

                for (int i = 1; i <= numeroCartas; i++)
                {
                    BarajaMazo mazo = new BarajaMazo();
                    List<Pocito> pocitosPrincipal = new List<Pocito>();
                    List<Pocito> pocitosColumna = new List<Pocito>();

                    var imgPrincipales = mazo.ObtenerCartas(5);
                    var imgSuperiores = mazo.ObtenerCartas(2);
                    var imgInferiores = mazo.ObtenerCartas(2);

                    //int fila = 0;
                    int columna = 0;
                    while (pocitosPrincipal.Count < 30)
                    {
                        columna++;

                        foreach (var x in imgPrincipales)
                        {
                            Imagen imgSuperior = new Imagen();

                            Pocito oPocito = new Pocito();
                            oPocito.Columna = columna;
                            oPocito.Fila = imgPrincipales.IndexOf(x) + 1;

                            oPocito.ImpPrincipal = x;
                            pocitosColumna.Add(oPocito);
                        }

                        ObtenerSuperiores(ref pocitosColumna, ref imgSuperiores);

                        imgInferiores.InsertRange(0, imgSuperiores);

                        pocitosColumna = pocitosColumna.OrderBy(oX => new Guid()).ToList();

                        ObtenerInferiores(ref pocitosColumna, ref imgInferiores);

                        imgPrincipales.Clear();
                        imgSuperiores.Clear();
                        imgInferiores.Clear();

                        pocitosPrincipal.AddRange(pocitosColumna);
                        pocitosColumna.Clear();

                        imgPrincipales = mazo.ObtenerCartas(5);
                        imgSuperiores = mazo.ObtenerCartas(2);
                        imgInferiores = mazo.ObtenerCartas(2);
                    }

                    cmdSql = "Insert into Cartas (idPaquete, ObjetoXml) Values (" + idPaquete + ", '" + pocitosPrincipal.ToXml().InnerXml + "')";
                    cnx.ExecuteNonQuery(cmdSql);

                    Imprimir(pocitosPrincipal, idPaquete);
                }
            }
        }

        private void GeneraCartaTradicional(int numeroCarta, int totalCartas, int filas, int columnas, bool incluyeDoble)
        {
            var filasxColumnas = filas * columnas;

            if ((filasxColumnas) > 54)
            {
                throw new Exception("El numero de filas[" + filasxColumnas + "] multiplicado por el de columnas excede el total de cartas disponibles [54]");
            }

            BarajaMazo oMazo = new BarajaMazo();
            CartaTradicional oCarta = new CartaTradicional(filas, columnas);

            Imagen doble = null;
            for (int i = 0; i < filas; i++) //fila
            {
                for (int y = 0; y < columnas; y++)
                {
                    var img = oMazo.ObtenerSiguiente();

                    if (i == 1 && y == 2)
                    {
                        doble = img;
                    }

                    if (i == 2 && y == 1)
                    {
                        if (doble != null)
                        {
                            oCarta.Imagenes[2, 1] = doble;
                        }
                    }
                    else
                    {
                        oCarta.Imagenes[i, y] = img;
                    }
                }
            }

            lblCartas.Text += oCarta.Imprimir(numeroCarta, totalCartas);
        }

        private string ImprimirColumna(int[] f1, List<Pocito> lstPocitos)
        {
            //var chkDisenio = ;
            var cmdColumna = "";
            int contador = 0;
            var c1 = new int[] { 1, 6, 11, 16, 21, 26 };
            var c5 = new int[] { 5, 10, 15, 20, 25, 30 };

            //var c1 = new int[] { 0, 0, 0, 0, 0, 0 };
            //var c5 = new int[] { 0, 0, 0, 0, 0, 0 };

            foreach (var y in f1)
            {
                contador++;
                var x = lstPocitos[y - 1];

                if (chkDisenio.Checked)
                {
                    cmdColumna += " <div class=\"general\" " + (contador == 3 ? "style=\"margin-right: 1%\"" : "") + "\">" +
                                  "  <div style=\"backgound-color:transparent\"> " +
                                  "     <div class=\"principal\">" +
                                  "         <img src=\"Imagenes/" + x.ImpPrincipal.Id + ".jpg\" />" +
                                  "     </div>  " +
                                  "     <div class=\"second\">" +
                                  "         <img src=\"Imagenes/" + x.ImgSuperior.Id +
                                                (x.PSuperior > 0 ? c1.Contains(y) ? "_1" : "_4" : "") + ".jpg\" />" +
                                  "     </div>  " +
                                  "     <div class=\"third\">" +
                                  "         <img src=\"Imagenes/" + x.ImgInferior.Id +
                                                (x.PInferior > 0 ? c5.Contains(y) ? "_1" : "_3" : "") + ".jpg\" />" +
                                  "     </div>  " +
                                  "  </div>" +
                                  " </div>";
                }
                else
                {
                    cmdColumna += " <div class=\"general\" " + (contador == 3 ? "style=\"margin-right: 1%\"" : "") + "\">" +
                                  " <div style=\"backgound-color:transparent\"> " +
                                  "     <div class=\"principal\">" +
                                    "         <img src=\"Imagenes/" + x.ImpPrincipal.Id + ".jpg\" />" +
                                    "     </div>  " +
                                    "     <div class=\"second\">" +
                                    "         <img src=\"Imagenes/" + x.ImgSuperior.Id +
                                                (x.PSuperior > 0 ? "_1" : "") + ".jpg\" />" +
                                    "     </div>  " +
                                    "     <div class=\"third\">" +
                                    "         <img src=\"Imagenes/" + x.ImgInferior.Id +
                                                (x.PInferior > 0 ? "_1" : "") + ".jpg\" />" +
                                    "     </div>  " +
                                    " </div>" +
                                    "</div>";
                }
            }

            return cmdColumna;
        }

        private void Imprimir(List<Pocito> lstPocitos, int idPaquete)
        {
            string cmdColumna = "<div id=\"parent\">";

            var c1 = new int[] { 1, 6, 11, 16, 21, 26 };
            var c2 = new int[] { 2, 7, 12, 17, 22, 27 };
            var c3 = new int[] { 3, 8, 13, 18, 23, 28 };
            var c4 = new int[] { 4, 9, 14, 19, 24, 29 };
            var c5 = new int[] { 5, 10, 15, 20, 25, 30 };

            //var c1 = new int[] { 1, 14, 12, 16, 29, 27 };
            //var c2 = new int[] { 4, 2, 15, 19, 17, 30 };
            //var c3 = new int[] { 7, 5, 3, 22, 20, 18 };
            //var c4 = new int[] { 10, 8, 6, 25, 23, 21 };
            //var c5 = new int[] { 13, 11, 9, 28, 26, 24 };

            var xml = lstPocitos.ToXml();

            cmdColumna += "<div id=\"content\">";

            cmdColumna += ImprimirColumna(c1, lstPocitos);
            cmdColumna += ImprimirColumna(c2, lstPocitos);
            cmdColumna += ImprimirColumna(c3, lstPocitos);
            cmdColumna += ImprimirColumna(c4, lstPocitos);
            cmdColumna += ImprimirColumna(c5, lstPocitos);

            cmdColumna += "</div>";

            //cmdColumna += "<div><div class=\"leyenda\">Creada automaticamente por jesus.fariass@gmail.com </div>" +
            //        "<div class=\"leyendaId\" style=\"float:right !important\">[" + idPaquete + "]</div></div>";

            cmdColumna += "</div>";

            lblCartas.Text += cmdColumna;
            var xPrinto = File.ReadAllText(Server.MapPath(".") + @"\HtmlPage1.html");
            xPrinto = xPrinto.Replace("<div/>", cmdColumna);
            xPrinto = xPrinto.Replace("src=\"Imagenes", "src=\"C:/imagenes");

            var htmlToImageConv = new NReco.ImageGenerator.HtmlToImageConverter();
            var jpgBytes = htmlToImageConv.GenerateImage(xPrinto, ImageFormat.Jpeg);

            var xY = byteArrayToImage(jpgBytes);

            //Escribe Texto
            Bitmap oBit = new Bitmap(xY);
            PointF firstLocation = new PointF(50f, 150f);


            var sxF = xY.Width - 210;
            var syF = xY.Height - 150;
            PointF secondLocation = new PointF(sxF, syF);

            string firstText = " jesus.fariass@gmail.com";

            Bitmap newBitmap;

            using (oBit)
            {
                using (Graphics graphics = Graphics.FromImage(oBit))
                {
                    graphics.FillRectangle(Brushes.Black, new Rectangle() { Height = 15, Width = 160, Location = new Point(50, 150) });
                    graphics.FillRectangle(Brushes.Black, new Rectangle() { Height = 15, Width = 160, Location = new Point(sxF, syF) });

                    using (Font arialFont = new Font("Arial", 10, FontStyle.Regular))
                    {
                        graphics.DrawString(firstText, arialFont, Brushes.White, firstLocation);
                        graphics.DrawString(firstText, arialFont, Brushes.White, secondLocation);
                    }
                }

                newBitmap = new Bitmap(oBit);
            }

            var fileName = DateTime.Now.Ticks;
            //var filePath = @"C:/Imagenes/Out/" + fileName + ".jpg";
            var filePath = @"C:/Imagenes/Out/" + txtCorreo.Text + "/" + idPaquete;

            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }

            newBitmap.Save(filePath + "/" + fileName + ".jpg");
            //xY.Save(@"C:/Imagenes/Out/" + fileName +".jpg");
        }

        public System.Drawing.Image byteArrayToImage(byte[] bytesArr)
        {
            MemoryStream memstr = new MemoryStream(bytesArr);
            var img = System.Drawing.Image.FromStream(memstr);
            return img;
        }

        private void ObtenerSuperiores(ref List<Pocito> lstPocitos, ref List<Imagen> imgSuperiores)
        {
            int cSuperior = 0;
            int idSuperior = 0;
            Imagen imgSuperior = null;

            foreach (var oPocito in lstPocitos)
            {
            intentaOtraVez:
                if (imgSuperior == null)
                {
                    imgSuperior = imgSuperiores.FirstOrDefault();
                    idSuperior = imgSuperior.Id;
                    cSuperior++;
                }

                if (cSuperior <= 3)
                {
                    oPocito.ImgSuperior = imgSuperior;
                    cSuperior++;
                }
                else
                {
                    imgSuperiores.Remove(imgSuperior);
                    imgSuperior = null;
                    cSuperior = 0;
                    goto intentaOtraVez;
                }
            }
        }

        private void ObtenerInferiores(ref List<Pocito> lstPocitos, ref List<Imagen> imgInferiores)
        {
            for (int i = 0; i < lstPocitos.Count; i++)
            {
                var oPocito = lstPocitos[i];

                if (i <= 2)
                {
                    oPocito.ImgInferior = imgInferiores[i];
                }
                else
                {
                    oPocito.ImgInferior = imgInferiores[i - 2];
                }
            }
        }

        protected void btnGenerar_Click(object sender, EventArgs e)
        {
            lblCartas.Text = "";
            var numeroCartas = txtNumeroCartas.Text.Parse<int>();
            //numeroCartas = 4;
            GeneraCartasPocito2(txtNumeroCartas.Text.Parse<int>());

            //GenerarCartasPocito(txtNumeroCartas.Text.Parse<int>());

            //for (int i = 1; i <= numeroCartas; i++)
            //{
            //    GeneraCartaTradicional(i, numeroCartas, 4, 4, false);
            //}
        }

        protected void btnGenerarMazo_Click(object sender, EventArgs e)
        {
            var htmlString = "<div>";
            var cartas = Directory.GetFiles(Server.MapPath(".") + "\\Imagenes");

            foreach (var x in cartas)
            {
                FileInfo fileInfo = new FileInfo(x);
                htmlString += "<div class=\"mazo\">";
                htmlString += "<img src=\"imagenes/starwars/" + fileInfo.Name + "\"/>";
                htmlString += "</div>";
            }

            htmlString += "</div>";

            lblCartas.Text = htmlString;
        }
    }
}