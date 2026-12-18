using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseApp.Models
{
    public class Товар
    {
        public int Код { get; set; }
        public string Наименование { get; set; }
        public string Артикул { get; set; }
        public int КодКатегории { get; set; }
        public string ЕдиницаИзмерения { get; set; }
        public decimal Цена { get; set; }
        public int МинимальныйОстаток { get; set; }
    }
}
