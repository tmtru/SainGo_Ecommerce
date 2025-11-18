using Application.Services.ImgService;
using CloudinaryDotNet.Actions;
using CloudinaryDotNet;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dtos.Common;

namespace Infrastructure.Services.ImageServices
{
	public class ImageService : IImageService
	{
		private readonly Cloudinary _cloudinary;

		public ImageService(Cloudinary cloudinary)
		{
			_cloudinary = cloudinary;
		}

		public async Task<UploadImageResultDto> UploadImageAsync(IFormFile file, string folder = "common")
		{
			using var stream = file.OpenReadStream();
			var uploadParams = new ImageUploadParams
			{
				File = new FileDescription(file.FileName, stream),
				Folder = folder,
				UseFilename = true,
				UniqueFilename = true,
				Overwrite = false
			};

			var result = await _cloudinary.UploadAsync(uploadParams);

			if (result.StatusCode != System.Net.HttpStatusCode.OK)
				throw new Exception("Upload failed: " + result.Error?.Message);

			return new UploadImageResultDto
			{
				Url = result.SecureUrl.ToString(),
				PublicId = result.PublicId
			};
		}
	}
}
