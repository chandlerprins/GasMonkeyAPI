using Google.Cloud.Firestore;

namespace GasMonkeyAPI.Models
{
    [FirestoreData]
    public class TelemetryDocument
    {
        [FirestoreProperty("ts")]
        public Timestamp Ts { get; set; } = Timestamp.FromDateTime(DateTime.UtcNow);

        [FirestoreProperty("temperature")]
        public double Temperature { get; set; }

        [FirestoreProperty("humidity")]
        public double Humidity { get; set; }

        [FirestoreProperty("ppmLPG_MQ2")]
        public double PpmLpgMq2 { get; set; }

        [FirestoreProperty("ppmCO_MQ2")]
        public double PpmCoMq2 { get; set; }

        [FirestoreProperty("ppmSmoke_MQ2")]
        public double PpmSmokeMq2 { get; set; }

        [FirestoreProperty("ppmCO2_MQ135")]
        public double PpmCo2Mq135 { get; set; }

        [FirestoreProperty("ppmLPG_MQ5")]
        public double PpmLpgMq5 { get; set; }

        [FirestoreProperty("ppmCO_MQ7")]
        public double PpmCoMq7 { get; set; }

        [FirestoreProperty("status")]
        public string Status { get; set; } = "SAFE";
    }
}
