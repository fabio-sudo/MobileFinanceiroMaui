using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiFinanceApp.Model
{
    public class GrupoTransacao
    {
        public string Periodo { get; set; }
        public string Tipo { get; set; }
        public decimal Total { get; set; }
    }
}
