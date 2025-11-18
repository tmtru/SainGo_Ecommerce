using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Common
{
	public class GhnProvinceResponse
	{
		public int code { get; set; }
		public string message { get; set; }
		public List<GhnProvince> data { get; set; } = new();
	}

	public class GhnProvince
	{
		public int ProvinceID { get; set; }
		public string ProvinceName { get; set; } = "";
	}

	public class GhnDistrictResponse
	{
		public int code { get; set; }
		public string message { get; set; }
		public List<GhnDistrict> data { get; set; } = new();
	}

	public class GhnDistrict
	{
		public int DistrictID { get; set; }
		public string DistrictName { get; set; } = "";
		public int ProvinceID { get; set; }
	}

	public class GhnWardResponse
	{
		public int code { get; set; }
		public string message { get; set; }
		public List<GhnWard> data { get; set; } = new();
	}

	public class GhnWard
	{
		public string WardCode { get; set; } = "";
		public string WardName { get; set; } = "";
		public int DistrictID { get; set; }
	}
}
