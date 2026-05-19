using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Hosting;
using OfficeOpenXml;
using WebClient.Exceptions;

namespace WebClient.Helper
{
    public static class StringHelpers
    {

        public static string GetTwoLetterOfName(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return "";
            }
            
            var chars = str.Split(" ");
            if(chars.Length > 1){
                return chars[0][0].ToString() + chars[1][0].ToString();
            }
            return chars[0][0].ToString();
        }

    }
}