using Microsoft.Extensions.Configuration;
using System;

namespace WebClient
{
    public static class AppSetting
    {
        public static string API_Base_ADRESS { get; private set; }

        public static void Initialize(IConfiguration configuration)
        {
            API_Base_ADRESS = new Uri(configuration["RemoteServices:BaseUrl"]).ToString();

        }
    }
}
