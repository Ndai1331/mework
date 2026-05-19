using Contract.Uploads;

namespace WebClient.Models
{
    public class HtmlEditorUploadFileCustomDialogModel
    {
        public FileDto? File { get; set; }
        public int ContainerWidth { get; set; } = 0;
        public int ContainerHeight { get; set; } = 0;

        public string? Url { get; set; }
        public string? AlternativeText { get; set; }
    }
}
