using Domain.TaskFiles;

namespace Contract.TaskFiles
{
    public class TaskFileWithNavPropertiesDto
    {
        public TaskFileDto TaskFile { get; set; }
        public string FileURL { get; set; }
    }
}