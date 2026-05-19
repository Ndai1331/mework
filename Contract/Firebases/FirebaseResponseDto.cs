namespace Contract.Firebases
{
    public class FirebaseResponseDto
    {
        public List<NotificationSendPayload> SendPayloads { set; get; } = new List<NotificationSendPayload>();
    }

    public class NotificationSendPayload
    {
        public string Token { set; get; }
        public string Title { set; get; }
        public string Content { set; get; }
        public object Payload
        {
            get
            {
                return new
                {
                    message = new
                    {
                        token = Token,
                        notification = new
                        {
                            title = Title,
                            body = Content
                        }

                    }
                };
            }
        }
    }
}
