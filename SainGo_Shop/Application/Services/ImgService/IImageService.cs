using Application.Dtos.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.ImgService
{
	public interface IImageService
	{
		Task<UploadImageResultDto> UploadImageAsync(IFormFile file, string folder = "common");
	}
}
