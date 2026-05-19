using System;

namespace SqlServ4r.Helper.Models
{
    public class Data
    {
        public string body { get; set; }

        public string title { get; set; }

        public string priority { get; set; }

        public string destinationCode { get; set; }
        public string sound { get; set; }
    }

    public class Message
    {
        public string token { get; set; }

        public Data data { get; set; }

        public Notification notification { get; set; }
        public APNS apns { get; set; } = new APNS();
    }

    public class Notification
    {
        public string title { get; set; }

        public string body { get; set; }
    }
    public class APNS
    {
        public APNSPayload payload { get; set; } = new APNSPayload();
    }
    public class APNSPayload
    {
        public APNSPayloadAPS aps { get; set; } = new APNSPayloadAPS();
    }

    public class APNSPayloadAPS
    {
        public string sound { get; set; } = "default";
    }
    public class Root
    {
        public Message message { get; set; }
    }
}
