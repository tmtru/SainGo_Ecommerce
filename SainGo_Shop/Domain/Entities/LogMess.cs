using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class LogMess 
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public DateTime? CreateDate { get; set; }

        public string? LogContent { get; set; }

        public int? StatusId { get; set; }

        public string? ProcessContent { get; set; }

        public int? TypeLog { get; set; }

        public string? CreateBy { get; set; }
    }
}
