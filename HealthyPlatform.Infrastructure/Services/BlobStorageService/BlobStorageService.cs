using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.Application.Interfaces.IBlobStorageService;
using HealthyPlatform.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client.Extensions.Msal;

namespace HealthyPlatform.Infrastructure.Services.BlobStorageService
{
    public class BlobStorageService : IBlobStorageService
    {
        private readonly BlobContainerClient _containerClient;

        public BlobStorageService(IOptions<BlobStorageSettings> options)
        {
            var settings = options.Value;

            //السطر ده بيعمل كائن(object) اسمه BlobServiceClient، وده الـ "بوابة" اللي بتوصّلك بـ Azure Storage Account بتاعك.
            var blobServiceClient =
                new BlobServiceClient(settings.ConnectionString);

            // Container(على Azure)   المكان / الفولدر الحقيقي اللي بتتخزن فيه الصور
            //_containerClient (في الكود)	الكائن اللي بتكلّم بيه الـ Container ده (ترفع، تمسح، تقرأ)

            _containerClient =
                blobServiceClient.GetBlobContainerClient(settings.ContainerName);
        }


        public async Task<string> UploadImageAsync(Stream imageStream,string fileName,string contentType)
        {
            await _containerClient.CreateIfNotExistsAsync(
                Azure.Storage.Blobs.Models.PublicAccessType.Blob);

            await _containerClient.SetAccessPolicyAsync(
                Azure.Storage.Blobs.Models.PublicAccessType.Blob);


            // اسم فريد
            var uniqueName = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";

            var blobClient = _containerClient.GetBlobClient(uniqueName);

            await blobClient.UploadAsync(
                imageStream,
                new BlobUploadOptions
                {
                    HttpHeaders = new BlobHttpHeaders
                    {
                        ContentType = contentType
                    }
                });

            return blobClient.Uri.ToString();
        }


        public async Task DeleteImageAsync(string fileName)
        {
            var blobClient = _containerClient.GetBlobClient(fileName);  

            await  blobClient.DeleteIfExistsAsync();
        }


    }
}
