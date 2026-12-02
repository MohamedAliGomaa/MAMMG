using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Infrastructure.Settings
{
    public class BlobStorageSettings
    {
        public string ConnectionString { get; set; } = string.Empty;    //بيحتوي على بيانات الاتصال بـ Azurite.

        public string ContainerName { get; set; } = string.Empty; //ContainerName: اسم المكان اللي هنخزن فيه الصور، عندنا اسمه test-images.

    }
}
