using HealthyPlatform.Application.DTOs.Notification;
using HealthyPlatform.Application.Interfaces.NotificationService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthyPlatform.WebAPI.Controllers.Notifications
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {

        private readonly INotificationService _notificationService;

        public NotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        //// مؤقت للتجربة فقط - هيتمسح بعد كده
        //[HttpPost("test")]
        //public async Task<IActionResult> CreateTest()
        //{
        //    await _notificationService.CreateAsync(
        //        UserId,
        //        "إشعار تجريبي",
        //        "ده إشعار للتأكد إن النظام شغال",
        //        "General");

        //    return Ok();
        //}



        /// <summary>إشعارات المستخدم.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<NotificationDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<List<NotificationDto>>> GetMine()
        {
            var notifications = await _notificationService.GetMineAsync(UserId);
            return Ok(notifications);
        }

        /// <summary>عدد الإشعارات غير المقروءة.</summary>
        [HttpGet("unread-count")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<int>> GetUnreadCount()
        {
            var count = await _notificationService.GetUnreadCountAsync(UserId);
            return Ok(count);
        }

        /// <summary>تعليم إشعار إنه مقروء. 204 لو تم، 404 لو الإشعار مش موجود.</summary>
        [HttpPut("{id}/read")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var success = await _notificationService.MarkAsReadAsync(id, UserId);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
