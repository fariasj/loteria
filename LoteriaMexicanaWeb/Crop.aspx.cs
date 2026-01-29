using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LoteriaMexicanaWeb
{
    public partial class Crop : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                var files = Directory.GetFiles("C:/Imagenes");
                var ceroArray = new int[] { 2, 3, 4, 6, 12, 14, 15, 20, 26, 32, 34, 38 };
                foreach (var g in files)
                {

                    if (g.IndexOf("_") > 0)
                    {
                        continue;
                    }
                    FileInfo oFileInfo = new FileInfo(g);
                    var imgToCrop = System.Drawing.Image.FromFile(g);

                    //saca la parte inferior
                    var rectangle = new Rectangle(0, (imgToCrop.Height / 2), imgToCrop.Width, (imgToCrop.Height / 2));

                    //saca la parte superior
                    //var rectangle = new Rectangle(0, 0, imgToCrop.Width, (imgToCrop.Height / 2));
                    var fileName = oFileInfo.Name.Substring(0, oFileInfo.Name.IndexOf('.'));
                    var indexY = 0;
                    if (!ceroArray.Contains(fileName.Parse<int>()))
                    {
                        indexY = (int)(imgToCrop.Height * .2);
                    }

                    //var rectangle = new Rectangle(0, indexY, imgToCrop.Width, (int)(imgToCrop.Height * .6));

                    var x = DAUtileriasSistema.CropImage(imgToCrop, rectangle, null);

                    x.Save("C:/Imagenes/Crop2/" + fileName + "_4.jpg", System.Drawing.Imaging.ImageFormat.Jpeg);
                }


            }
        }
    }
}