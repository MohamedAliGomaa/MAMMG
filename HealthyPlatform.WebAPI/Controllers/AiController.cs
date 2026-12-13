using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.Infrastructure.Persistence;
using HealthyPlatform.WebAPI.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        private readonly ApplicationDbContext _dbContext;

        public AiController(IAiService aiService, ApplicationDbContext dbContext)
        {
            _aiService = aiService;
            _dbContext = dbContext;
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
            // A valid JWT can outlive its account. Check the Identity primary key
            // for every AI request, including routes that do not send X-User-Id.
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId) ||
                !await _dbContext.Users.AnyAsync(user => user.Id == userId, cancellationToken))
            {
                const string message = "المستخدم غير موجود";
                return Unauthorized(ApiResponse<object>.Failure(message, message));
            }

            // Reject known oversized bodies before opening a connection to the AI service.
            var maxBodySize = HttpContext.Features.Get<IHttpMaxRequestBodySizeFeature>()?.MaxRequestBodySize;
            if (maxBodySize is long limit && Request.ContentLength is long length && length > limit)
            {
                return StatusCode(StatusCodes.Status413PayloadTooLarge, new
                {
                    error = "request_body_too_large",
                    message = "حجم الطلب أكبر من الحد المسموح به."
                });
            }

            var result = await _aiService.ForwardAsync(
                method,
                path,
                Request.QueryString.Value,
                method == HttpMethod.Get ? null : Request.Body,
                Request.ContentType,
                Request.ContentLength,
                withUserId ? userId : null,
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
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("food/predict")]
        public Task<IActionResult> PredictFood(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "food/predict", cancellationToken: cancellationToken);

        // POST /api/ai/water/predict
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("water/predict")]
        public Task<IActionResult> PredictWater(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "water/predict", cancellationToken: cancellationToken);
        #endregion

        #region Food v1 (photo analysis)
        // POST /api/ai/v1/food/analyze  (multipart/form-data: image, dish_id, grams, portion_multiplier, plate_diameter_cm, top_k)
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/food/analyze")]
        public Task<IActionResult> AnalyzeFood(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/food/analyze", cancellationToken: cancellationToken);

        // POST /api/ai/v1/food/recognize  (multipart/form-data: image, top_k)
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/food/recognize")]
        public Task<IActionResult> RecognizeFood(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/food/recognize", cancellationToken: cancellationToken);

        // POST /api/ai/v1/food/portion  (multipart/form-data: dish_id, grams, portion_multiplier, plate_diameter_cm)
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/food/portion")]
        public Task<IActionResult> EstimateFoodPortion(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/food/portion", cancellationToken: cancellationToken);

        // GET /api/ai/v1/catalog/dishes?q=&limit=
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("v1/catalog/dishes")]
        public Task<IActionResult> DishCatalog(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Get, "v1/catalog/dishes", cancellationToken: cancellationToken);

        // GET /api/ai/v1/catalog/dishes/{dishId}?grams=
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("v1/catalog/dishes/{dishId}")]
        public Task<IActionResult> DishDetail(string dishId, CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Get, $"v1/catalog/dishes/{Uri.EscapeDataString(dishId)}", cancellationToken: cancellationToken);
        #endregion

        #region Water v1
        // POST /api/ai/v1/water/target
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/water/target")]
        public Task<IActionResult> WaterTarget(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/water/target", cancellationToken: cancellationToken);

        // POST /api/ai/v1/water/log  (X-User-Id من الـ Token)
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/water/log")]
        public Task<IActionResult> LogWater(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/water/log", withUserId: true, cancellationToken: cancellationToken);

        // GET /api/ai/v1/water/today?day=YYYY-MM-DD  (X-User-Id من الـ Token)
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("v1/water/today")]
        public Task<IActionResult> WaterToday(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Get, "v1/water/today", withUserId: true, cancellationToken: cancellationToken);
        #endregion

        #region Voice
        // POST /api/ai/v1/voice/parse
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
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
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/log/voice")]
        public Task<IActionResult> LogVoice(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/log/voice", withUserId: true, cancellationToken: cancellationToken);
        #endregion

        #region Chat
        // POST /api/ai/v1/chat
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/chat")]
        public Task<IActionResult> Chat(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/chat", withUserId: true, cancellationToken: cancellationToken);

        // POST /api/ai/v1/chat/welcome
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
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
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/daily-plan")]
        public Task<IActionResult> DailyPlan(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/daily-plan", cancellationToken: cancellationToken);

        // POST /api/ai/v1/labs/read  (multipart/form-data: file, lang, sex)
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/labs/read")]
        public Task<IActionResult> ReadLabs(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/labs/read", cancellationToken: cancellationToken);

        // POST /api/ai/v1/labs/read-text
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/labs/read-text")]
        public Task<IActionResult> ReadLabsText(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/labs/read-text", cancellationToken: cancellationToken);

        // POST /api/ai/v1/vitals/analyze
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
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
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/medicines/guide")]
        public Task<IActionResult> MedicineGuide(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/medicines/guide", cancellationToken: cancellationToken);

        // POST /api/ai/v1/barcode/lookup
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/barcode/lookup")]
        public Task<IActionResult> BarcodeLookup(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/barcode/lookup", cancellationToken: cancellationToken);

        // GET /api/ai/v1/barcode/{barcode}
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("v1/barcode/{barcode}")]
        public Task<IActionResult> BarcodeProduct(string barcode, CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Get, $"v1/barcode/{Uri.EscapeDataString(barcode)}", cancellationToken: cancellationToken);
        #endregion

        #region Log & progress  (كلها X-User-Id من الـ Token)
        // POST /api/ai/v1/log/meal
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/log/meal")]
        public Task<IActionResult> LogMeal(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/log/meal", withUserId: true, cancellationToken: cancellationToken);

        // GET /api/ai/v1/log/day?day=YYYY-MM-DD
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("v1/log/day")]
        public Task<IActionResult> LogDay(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Get, "v1/log/day", withUserId: true, cancellationToken: cancellationToken);

        // POST /api/ai/v1/log/weight
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/log/weight")]
        public Task<IActionResult> LogWeight(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/log/weight", withUserId: true, cancellationToken: cancellationToken);

        // POST /api/ai/v1/log/insights
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/log/insights")]
        public Task<IActionResult> LogInsights(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/log/insights", withUserId: true, cancellationToken: cancellationToken);

        // POST /api/ai/v1/progress/forecast
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/progress/forecast")]
        public Task<IActionResult> ProgressForecast(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/progress/forecast", withUserId: true, cancellationToken: cancellationToken);
        #endregion

        #region Plan & swaps
        // POST /api/ai/v1/plan/targets
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/plan/targets")]
        public Task<IActionResult> PlanTargets(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/plan/targets", cancellationToken: cancellationToken);

        // POST /api/ai/v1/plan/weekly
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/plan/weekly")]
        public Task<IActionResult> PlanWeekly(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/plan/weekly", cancellationToken: cancellationToken);

        // POST /api/ai/v1/swaps
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [HttpPost("v1/swaps")]
        public Task<IActionResult> Swaps(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Post, "v1/swaps", cancellationToken: cancellationToken);
        #endregion

        #region Meta
        // GET /api/ai/v1/meta/models
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("v1/meta/models")]
        public Task<IActionResult> MetaModels(CancellationToken cancellationToken)
            => ForwardAsync(HttpMethod.Get, "v1/meta/models", cancellationToken: cancellationToken);
        #endregion
    }
}
