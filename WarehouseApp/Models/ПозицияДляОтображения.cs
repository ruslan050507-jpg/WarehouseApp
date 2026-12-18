using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseApp.Models
{
    public class ПозицияДляОтображения
    {
        public int КодТовара { get; set; }
        public string Наименование { get; set; }
        public int Количество { get; set; }
    }
}
