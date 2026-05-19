using System.ComponentModel.DataAnnotations;

namespace Contract.TheKhachHang
{
    public class CardTypeDto
    {
        public int Id { get; set; }
        public string No { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Value { get; set; } = 0;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }

    public class CreateUpdateCardTypeDto
    {
        public int? Id { get; set; } = 0;
        [Required(ErrorMessage = "Mã loại thẻ không được để trống")]
        public string? No { get; set; }
        [Required(ErrorMessage = "Tên loại thẻ không được để trống")]
        public string? Name { get; set; }
        public decimal Value { get; set; } = 0;
        public string? Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public Guid? CreatedBy { get; set; }

        public string? CreatedByUserName { get; set; }

        public Guid? UpdatedBy { get; set; }

        public string? UpdatedByUserName { get; set; }
    }

    public class SearchResponseDto<T>
    {
        public int TotalItem { set; get; } = 0;
        public List<T> Result { set; get; } = new List<T>();
    }
}