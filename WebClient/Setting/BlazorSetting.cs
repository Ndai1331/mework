namespace WebClient.Setting
{
    public static class BlazorSetting
    {
       public const long Document_FILE_LENGTH_LIMIT = 25214400;
       public const long Avatar_LENGTH_LIMIT = 15214400;

       public static string BrandURL { get; set; }
       public static string IconURL { get; set; }
        public static string Code { get; set; }

        public static bool IsEnableAssignedJob { get; set; }

        public const string RZInputFile_FILE_ACCEPT_IMAGE = "image/png, image/jpeg, image/gif";
        public const string RZInputFile_FILE_ACCEPT = "application/pdf, image/*, video/*,application/msword, application/vnd.ms-excel, application/vnd.ms-powerpoint,text/plain,application/zip";
    }
}