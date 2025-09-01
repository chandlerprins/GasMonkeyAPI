using GasMonkeyAPI.Models;
using Google.Cloud.Firestore;

namespace GasMonkeyAPI.Services
{
    public class FirestoreService
    {
        private readonly FirestoreDb _db;
        public FirestoreService(FirestoreDb db) => _db = db;

        // Devices collection root
        private CollectionReference Devices => _db.Collection("devices");

        public DocumentReference DeviceDoc(string deviceId) => Devices.Document(deviceId);
        public CollectionReference TelemetryCollection(string deviceId) => DeviceDoc(deviceId).Collection("telemetry");
        public CollectionReference FcmTokensCollection(string deviceId) => DeviceDoc(deviceId).Collection("fcmTokens");
        public CollectionReference AlertsCollection(string deviceId) => DeviceDoc(deviceId).Collection("alerts");

        public async Task EnsureDeviceExistsAsync(string deviceId)
        {
            var docRef = DeviceDoc(deviceId);
            var snap = await docRef.GetSnapshotAsync();
            if (!snap.Exists)
            {
                var device = new DeviceDocument { Id = deviceId, DeviceName = deviceId, LastStatus = "SAFE" };
                await docRef.SetAsync(device);
            }
        }

        public async Task AddTelemetryAsync(string deviceId, TelemetryDocument telemetry)
        {
            telemetry.Ts = Timestamp.FromDateTime(DateTime.UtcNow);
            await TelemetryCollection(deviceId).AddAsync(telemetry);
            // update device summary
            var deviceRef = DeviceDoc(deviceId);
            var updates = new Dictionary<string, object>
        {
            { "lastSeen", Timestamp.FromDateTime(DateTime.UtcNow) },
            { "lastStatus", telemetry.Status }
        };
            await deviceRef.SetAsync(updates, SetOptions.MergeAll);
        }

        public async Task<TelemetryDocument?> GetLatestTelemetryAsync(string deviceId)
        {
            var q = TelemetryCollection(deviceId).OrderByDescending("ts").Limit(1);
            var snap = await q.GetSnapshotAsync();
            var doc = snap.Documents.FirstOrDefault();
            return doc?.ConvertTo<TelemetryDocument>();
        }

        public async Task<List<TelemetryDocument>> GetTelemetryHistoryAsync(string deviceId, int limit = 100)
        {
            var q = TelemetryCollection(deviceId).OrderByDescending("ts").Limit(limit);
            var snap = await q.GetSnapshotAsync();
            var list = snap.Documents.Select(d => d.ConvertTo<TelemetryDocument>()).ToList();
            list.Reverse(); // oldest -> newest
            return list;
        }

        public async Task AddAlertAsync(string deviceId, object alert)
        {
            await AlertsCollection(deviceId).AddAsync(alert);
        }

        public async Task AddFcmTokenAsync(string deviceId, string token)
        {
            // Avoid duplicates: find existing
            var col = FcmTokensCollection(deviceId);
            var existing = await col.WhereEqualTo("token", token).Limit(1).GetSnapshotAsync();
            if (!existing.Any())
            {
                await col.AddAsync(new { token = token, createdAt = Timestamp.FromDateTime(DateTime.UtcNow) });
            }
        }

        public async Task<List<string>> GetFcmTokensAsync(string deviceId)
        {
            var snap = await FcmTokensCollection(deviceId).GetSnapshotAsync();
            return snap.Documents.Select(d => d.GetValue<string>("token")).Where(t => !string.IsNullOrEmpty(t)).ToList();
        }
    }
}
