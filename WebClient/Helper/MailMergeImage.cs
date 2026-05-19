using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
namespace WebClient.Helper
{
    public class MailMergeImage
    {
        public static async Task<bool> Execute(string documentUrlFile,
            string userSignImgUrl, string textToReplaceWithSignImg, string fileExt)
        {
            byte[] fileBytes;
            try
            {

                bool hasSignImage = !string.IsNullOrEmpty(userSignImgUrl);


                using (HttpClient client = new HttpClient())
                {
                    // Tải file từ URL dưới dạng mảng byte.
                    fileBytes = await client.GetByteArrayAsync(documentUrlFile);
                    // Lưu file vào Template.docx
                    File.WriteAllBytes(Path.GetFullPath($"wwwroot/data/Template{fileExt}"), fileBytes);
                    fileBytes = null;
                    if (hasSignImage)
                    {
                        fileBytes = await client.GetByteArrayAsync(userSignImgUrl);
                        File.WriteAllBytes(Path.GetFullPath(@"wwwroot/data/logo.png"), fileBytes);
                    }
                }

                using (FileStream fileStream = new FileStream(Path.GetFullPath($"wwwroot/data/Template{fileExt}"), FileMode.Open, FileAccess.ReadWrite))
                {
                    // Opens the template document.
                    using (WordDocument document = new WordDocument(fileStream, fileExt == ".docx" ? FormatType.Docx : FormatType.Doc))
                    {

                        if (hasSignImage)
                        {
                            WParagraph paragraph = new WParagraph(document);
                            FileStream imageStream = new FileStream(Path.GetFullPath(@"wwwroot/data/logo.png"), FileMode.Open, FileAccess.ReadWrite);

                            WPicture picture = paragraph.AppendPicture(imageStream) as WPicture;
                            picture.Height = 80;
                            picture.Width = 150;

                            TextSelection newSelection = new TextSelection(paragraph, 0, 1);
                            TextBodyPart bodyPart = new TextBodyPart(document);
                            bodyPart.BodyItems.Add(paragraph);
                            document.Replace($"<<{textToReplaceWithSignImg}>>", bodyPart, true, true);
                            imageStream.Close();
                            imageStream = null;
                            File.Delete(Path.GetFullPath(@"wwwroot/data/logo.png"));
                        }

                        using (FileStream outputStream = new FileStream(Path.GetFullPath($"wwwroot/data/Result{fileExt}"), FileMode.Create, FileAccess.ReadWrite))
                        {
                            document.Save(outputStream, fileExt == ".docx" ? FormatType.Docx : FormatType.Doc);
                        }
                    }
                }

                fileBytes = null;
                File.Delete(Path.GetFullPath($"wwwroot/data/Template{fileExt}"));
                return true;
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                return false;
            }

        }

        #region Helper methods
        /// <summary>
        /// Represents the method that handles MergeImageField event.
        /// </summary>
        private static void MergeField_ProductImage(object sender, MergeImageFieldEventArgs args)
        {
            //Binds image from URL during mail merge.
            if (args.FieldName == "Logo" || args.FieldName == "ELECTRONICSIGNATURE01")
            {
                string ProductFileName = args.FieldValue.ToString();
                System.Net.WebClient client = new System.Net.WebClient();
                //Download the image from URL as byte array.
                byte[] imageBytes = client.DownloadData(ProductFileName);
                MemoryStream ms = new MemoryStream(imageBytes);
                //Set the retrieved image from the memory stream.
                args.ImageStream = ms;

                //Gets the picture to be merged for image merge field.
                WPicture picture = args.Picture;
                //Resizes the picture.
                picture.Height = 80;
                picture.Width = 150;
            }
        }
        #endregion
    }
}
