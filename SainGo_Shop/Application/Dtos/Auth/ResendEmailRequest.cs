using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Auth
{
	public class ResendEmailRequest
	{
		public string Email { get; set; } = string.Empty;
	}
}
