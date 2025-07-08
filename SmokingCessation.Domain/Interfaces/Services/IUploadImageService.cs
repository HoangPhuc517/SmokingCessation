using Microsoft.AspNetCore.Http;

namespace SmokingCessation.Domain.Interfaces.Services
{
	public interface IUploadImageService
	{
		Task<string> UploadImageAsync(IFormFile file);
		Task<List<string>> UploadListImageAsync(List<IFormFile> files);
	}
}
