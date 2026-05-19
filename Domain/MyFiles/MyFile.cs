using System;
using Domain.DocumentFiles;

namespace Domain.MyFiles
{
	public class MyFile
	{
        public Guid Id { get; set; }
        public Guid? DocumentFileId { get; set; }
        public Guid? TemplateSignFileId { get; set; }
        public virtual DocumentFile? DocumentFile { get; set; }
    }
}

