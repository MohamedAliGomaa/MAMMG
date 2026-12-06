using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Profile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Interfaces
{
    public interface IProfileService
    {
        Task<ApiResponse<UserProfileDto>> GetProfileAsync(string userId);
        Task<ApiResponse<UserProfileDto>> UpdateProfileAsync(string userId, UpdateProfileDto dto);

        //// Azure ال 2 ميثود ال هضيفهم دول ضيفتهم فى مرحلة متاخره شوية علشان اتعلم ازاى ارفع صورة على 

        //Task<ApiResponse<UserProfileDto>> UploadProfileImageAsync(
        //   string userId,
        //   Stream imageStream,
        //   string fileName,
        //   string contentType);

        //Task<ApiResponse<UserProfileDto>> DeleteProfileImageAsync(string userId);

    }
}
