using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseApp.Models
{
    public class Пользователь
    {
        public int Код { get; set; }
        public string Логин { get; set; }
        public string ХешПароля { get; set; }
        public string Соль { get; set; }
        public int КодРоли { get; set; }
        public string НазваниеРоли { get; set; }
    }
}
