using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashFlow_.Model
{
    public class ContaModel
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public bool CartaoCredito { get; set; }
        public decimal LimiteFatura {  get; set; }
        public bool Voucher { get; set;  }
        public decimal LimiteVoucher { get; set; }
    }
}
