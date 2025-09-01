using Google.Cloud.Firestore;

namespace GasMonkeyAPI.Models
{
    [FirestoreData]
    public class DeviceDocument
    {
        [FirestoreDocumentId]
        public string Id { get; set; } = string.Empty;

        [FirestoreProperty("deviceName")]
        public string DeviceName { get; set; } = "GasDevice";

        // optional: owner, settings etc.
        [FirestoreProperty("lastSeen")]
        public Timestamp? LastSeen { get; set; }

        [FirestoreProperty("lastStatus")]
        public string LastStatus { get; set; } = "SAFE";
    }
}
