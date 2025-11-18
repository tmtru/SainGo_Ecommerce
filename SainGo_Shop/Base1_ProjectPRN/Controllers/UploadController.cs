using Application.Dtos.Common;
using Application.Services.ImgService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SainGoMart.Controllers
{
	[Route("api/admin/[controller]")]
	[ApiController]
	public class UploadController : ControllerBase
	{
		private readonly IImageService _imageService;

		public UploadController(IImageService imageService)
		{
			_imageService = imageService;
		}

		[HttpPost("single")]
		public async Task<IActionResult> UploadImage(IFormFile file)
		{
			if (file == null || file.Length == 0)
				return Ok(new ApiResponse<string>(false, "Không có file", null, 400));

			var result = await _imageService.UploadImageAsync(file, "products");
			return Ok(new ApiResponse<string>(true, "Upload thành công", result.Url, 200));
		}


		[HttpPost("multiple")]
		public async Task<IActionResult> UploadMultiple(List<IFormFile> files)
		{
			if (files == null || !files.Any())
				return Ok(new ApiResponse<string>(false, "Không có file", null, 400));

			var urls = new List<string>();
			foreach (var file in files)
			{
				var result = await _imageService.UploadImageAsync(file, "products");
				urls.Add(result.Url);
			}

			return Ok(new ApiResponse<List<string>>(true, "Upload nhiều ảnh thành công", urls, 200));
		}
	}

}
