using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Settings
{
    public class Notification
    {
        public string Id { get; set; } = null!;

        public string UserId { get; set; } = null!;

        public string Type { get; set; } = null!;

        public string Title { get; set; } = null!;

        public string Message { get; set; } = null!;

        public bool? IsRead { get; set; }

        public string? SendMethod { get; set; }

        public string? RelatedId { get; set; }

        public string? RelatedTable { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public DateTime? DeletedAt { get; set; }

    }
}
