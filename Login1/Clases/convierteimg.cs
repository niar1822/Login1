using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Login1.Clases
{
    internal class Convierteimg
    {
        public static Image bytearraytoimage(byte[] bytearrayIn)
        {
            MemoryStream ms = new MemoryStream(bytearrayIn);
            return Image.FromStream(ms);
        }

        public static byte[] imagetobytearray(Image imageIn)
        {
            MemoryStream ms = new MemoryStream();
            imageIn.Save(ms, ImageFormat.Jpeg);
            return ms.ToArray();
        }

    }
}
