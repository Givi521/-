using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Podgotovka
{
    public partial class Товар
    {
        public string FullImagePath
        {
            get
            {
                if (string.IsNullOrEmpty(Фото))
                    Фото = "picture.png";

                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string fullPath = Path.Combine(basePath, "Assets", Фото);

                return File.Exists(fullPath) ? fullPath : null;
            }
        }

        public decimal Цена_со_скидкой
        {
            get
            {
                return Цена * (1 - (decimal)ДействующаяСкидка / 100);
            }
        }
    }
}