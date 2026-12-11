using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.WebAPI.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthyPlatform.WebAPI.Controllers
{
    // بروكسي خدمة الذكاء الاصطناعي
    // الفرونت بينادي /api/ai/... بدل ما ينادي الخدمة مباشرة، والسيرفر بيضيف X-API-Key
    // الرد بيرجع زي ما الخدمة رجعته (بودي JSON + نفس الـ status) من غير ApiResponse
    [ApiController]
    [Route("api/ai")]
    [Authorize]
    [DisableFormValueModelBinding]
    public class AiController : ControllerBase
    {
        private readonly IAiService _aiService;

        public AiController(IAiService aiService)
        {
            _aiService = aiService;
        }

        #region Forward
        // البودي بيتقرا من Request.Body زي ما هو (بايتس)، عشان الـ multipart يوصل بنفس الـ boundary
        // و X-User-Id بيتاخد من الـ Token مش من العميل
        private async Task<IActionResult> ForwardAsync(
            HttpMethod method,
            string path,
            bool withUserId = false,
            CancellationToken cancellationToken = default)
        {
            var userId = withUserId ? User.FindFirstValue(ClaimTypes.NameIdentifier) : null;

            var result = await _aiService.ForwardAsync(
                method,
                path,
                Request.QueryString.Value,
                method == HttpMethod.Get ? null : Request.Body,
                Request.ContentType,
                Request.ContentLength,
                userId,
                cancellationToken);

            return new ContentResult
            {
                StatusCode = result.StatusCode,
                Content = result.Body,
                ContentType = result.ContentType
            };
        }
        #endregion

        #region Food & water
        // POST /api/ai/food/predict  (multipart/form-data: image, portion_multiplier, dish_id_override)
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost("food/predict")]
        public Task<IActionResult> PredictFood(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "food/predict", cancellationToken: cancellationToken);

        // POST /api/ai/water/predict
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost("water/predict")]
        public Task<IActionResult> PredictWater(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "water/predict", cancellationToken: cancellationToken);
        #endregion

        #region Voice
        // POST /api/ai/v1/voice/parse
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost("v1/voice/parse")]
        public Task<IActionResult> ParseVoice(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/voice/parse", cancellationToken: cancellationToken);

        // GET /api/ai/v1/voice/status
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("v1/voice/status")]
        public Task<IActionResult> VoiceStatus(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Get, "v1/voice/status", cancellationToken: cancellationToken);

        // POST /api/ai/v1/log/voice?day=YYYY-MM-DD&dry_run=true  (multipart/form-data: audio)
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost("v1/log/voice")]
        public Task<IActionResult> LogVoice(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/log/voice", withUserId: true, cancellationToken: cancellationToken);
        #endregion

        #region Chat
        // POST /api/ai/v1/chat
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost("v1/chat")]
        public Task<IActionResult> Chat(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/chat", withUserId: true, cancellationToken: cancellationToken);

        // POST /api/ai/v1/chat/welcome
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost("v1/chat/welcome")]
        public Task<IActionResult> ChatWelcome(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/chat/welcome", cancellationToken: cancellationToken);

        // GET /api/ai/v1/chat/topics
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("v1/chat/topics")]
        public Task<IActionResult> ChatTopics(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Get, "v1/chat/topics", cancellationToken: cancellationToken);
        #endregion

        #region Plan, labs, vitals
        // POST /api/ai/v1/daily-plan
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost("v1/daily-plan")]
        public Task<IActionResult> DailyPlan(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/daily-plan", cancellationToken: cancellationToken);

        // POST /api/ai/v1/labs/read  (multipart/form-data: file, lang, sex)
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost("v1/labs/read")]
        public Task<IActionResult> ReadLabs(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/labs/read", cancellationToken: cancellationToken);

        // POST /api/ai/v1/labs/read-text
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost("v1/labs/read-text")]
        public Task<IActionResult> ReadLabsText(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/labs/read-text", cancellationToken: cancellationToken);

        // POST /api/ai/v1/vitals/analyze
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost("v1/vitals/analyze")]
        public Task<IActionResult> AnalyzeVitals(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/vitals/analyze", cancellationToken: cancellationToken);
        #endregion

        #region Medicines & barcode
        // GET /api/ai/v1/medicines/needs
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("v1/medicines/needs")]
        public Task<IActionResult> MedicineNeeds(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Get, "v1/medicines/needs", cancellationToken: cancellationToken);

        // POST /api/ai/v1/medicines/guide
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost("v1/medicines/guide")]
        public Task<IActionResult> MedicineGuide(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/medicines/guide", cancellationToken: cancellationToken);

        // POST /api/ai/v1/barcode/lookup
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost("v1/barcode/lookup")]
        public Task<IActionResult> BarcodeLookup(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/barcode/lookup", cancellationToken: cancellationToken);
        #endregion
    }
}
