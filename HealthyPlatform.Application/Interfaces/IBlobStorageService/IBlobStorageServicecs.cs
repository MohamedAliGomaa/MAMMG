using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Interfaces.IBlobStorageService
{
    public interface IBlobStorageService
    {
        Task<string> UploadImageAsync(Stream imageStream,
            string fileName,
            string contentType);

        Task DeleteImageAsync(string fileName);

    }
}
