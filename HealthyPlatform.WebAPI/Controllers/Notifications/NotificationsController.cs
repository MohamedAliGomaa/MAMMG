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



        [HttpGet]
        public async Task<ActionResult<List<NotificationDto>>> GetMine()
        {
            var notifications = await _notificationService.GetMineAsync(UserId);
            return Ok(notifications);
        }

        [HttpGet("unread-count")]
        public async Task<ActionResult<int>> GetUnreadCount()
        {
            var count = await _notificationService.GetUnreadCountAsync(UserId);
            return Ok(count);
        }

        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var success = await _notificationService.MarkAsReadAsync(id, UserId);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
