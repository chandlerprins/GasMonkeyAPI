using GasMonkeyAPI.Models;
using GasMonkeyAPI.Services;
using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Mvc;

namespace GasMonkeyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SensorController : ControllerBase
    {
        private readonly FirestoreService _fs;
        private readonly FcmService _fcm;

        public SensorController(FirestoreService fs, FcmService fcm)
        {
            _fs = fs;
            _fcm = fcm;
        }

        // POST api/sensor/telemetry
        [HttpPost("telemetry")]
        public async Task<IActionResult> PostTelemetry([FromBody] TelemetryPayload payload)
        {
            if (payload == null || string.IsNullOrWhiteSpace(payload.DeviceId))
                return BadRequest(new { ok = false, message = "deviceId required" });

            await _fs.EnsureDeviceExistsAsync(payload.DeviceId);

            var tele = new TelemetryDocument
            {
                Temperature = payload.Temperature,
                Humidity = payload.Humidity,
                PpmLpgMq2 = payload.PpmLpg_MQ2,
                PpmCoMq2 = payload.PpmCo_MQ2,
                PpmSmokeMq2 = payload.PpmSmoke_MQ2,
                PpmCo2Mq135 = payload.PpmCO2_MQ135,
                PpmLpgMq5 = payload.PpmLpg_MQ5,
                PpmCoMq7 = payload.PpmCO_MQ7,
                Status = string.IsNullOrWhiteSpace(payload.Status) ? "SAFE" : payload.Status
            };

            await _fs.AddTelemetryAsync(payload.DeviceId, tele);

            // If alert, create an alert doc and push notification to tokens for this device
            if (!string.Equals(tele.Status, "SAFE", StringComparison.OrdinalIgnoreCase))
            {
                var alertObj = new
                {
                    ts = Timestamp.FromDateTime(DateTime.UtcNow),
                    status = tele.Status,
                    message = $"Alert: {tele.Status}"
                };
                await _fs.AddAlertAsync(payload.DeviceId, alertObj);

                var tokens = await _fs.GetFcmTokensAsync(payload.DeviceId);
                await _fcm.SendPushToTokensAsync(tokens, "Gas Alert", $"{payload.DeviceId}: {tele.Status}");
            }

            return Ok(new { ok = true });
        }

        // GET api/sensor/latest/{deviceId}
        [HttpGet("latest/{deviceId}")]
        public async Task<IActionResult> GetLatest(string deviceId)
        {
            var latest = await _fs.GetLatestTelemetryAsync(deviceId);
            if (latest == null) return NotFound(new { ok = false, message = "no telemetry" });
            return Ok(new { ok = true, data = latest });
        }

        // GET api/sensor/history/{deviceId}?limit=200
        [HttpGet("history/{deviceId}")]
        public async Task<IActionResult> GetHistory(string deviceId, [FromQuery] int limit = 200)
        {
            var history = await _fs.GetTelemetryHistoryAsync(deviceId, limit);
            return Ok(new { ok = true, data = history });
        }

        // POST api/sensor/{deviceId}/register-fcm
        // Body: { "token": "..." }
        [HttpPost("{deviceId}/register-fcm")]
        public async Task<IActionResult> RegisterFcm(string deviceId, [FromBody] FcmRegisterPayload payload)
        {
            if (string.IsNullOrWhiteSpace(payload?.Token)) return BadRequest(new { ok = false, message = "token required" });
            await _fs.EnsureDeviceExistsAsync(deviceId);
            await _fs.AddFcmTokenAsync(deviceId, payload.Token);
            return Ok(new { ok = true });
        }
    }

    public class TelemetryPayload
    {
        public string DeviceId { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public double Humidity { get; set; }
        public double PpmLpg_MQ2 { get; set; }
        public double PpmCo_MQ2 { get; set; }
        public double PpmSmoke_MQ2 { get; set; }
        public double PpmCO2_MQ135 { get; set; }
        public double PpmLpg_MQ5 { get; set; }
        public double PpmCO_MQ7 { get; set; }
        public string? Status { get; set; }
    }

    public class FcmRegisterPayload
    {
        public string Token { get; set; } = string.Empty;
    }
}
