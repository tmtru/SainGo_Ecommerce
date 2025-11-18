using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Common
{
	public class UploadImageResultDto
	{
		public string Url { get; set; } = null!;
		public string PublicId { get; set; } = null!;
	}
}
