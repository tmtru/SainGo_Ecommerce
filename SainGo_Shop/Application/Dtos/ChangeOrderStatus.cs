using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class ChangeOrderStatusRequest
    {
        public string OrderId { get; set; }
        public string StatusId { get; set; }
    }

}
