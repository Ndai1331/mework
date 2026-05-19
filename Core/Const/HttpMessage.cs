namespace Core.Const
{
    public static class HttpMessage
    {
        public const string NotFound = "Không tìm thấy!";
        public const string NoPermission = "Không có quyền truy cập";


        public const  string CheckInformation = "Kiểm tra lại tên/mật khẩu";
        public const  string Ok = "Thành công";
        public static DuplicateMessage Duplicate = new DuplicateMessage();
        public const string ServerError = "Lỗi máy chủ";
        public const string InvalidExtension = "Kiểm tra lại đuôi mở rộng của file";
        public const string Unauthorized = "Không được phép";
        public const string Conflict = "Hoạt động đã được cập nhật bởi người dùng khác";
        public const  string EmptyContent = "Nội dung trống";
        public const  string TemplateNotFound = "Không tìm thấy mẫu";
        public static  InvalidBusiness InvalidBusiness = new InvalidBusiness();
        public static SendingFileMessage SendingFile = new SendingFileMessage();
        public static UserReviewMessage UserReview = new UserReviewMessage();

    }

    public  class DuplicateMessage
    {
        public string DuplicateName = "Duplicate Name";
        public string DuplicateEmail = "Duplicate Email";
        public string DuplicatePhoneNumber = "Số điện thoại trùng lặp";
        public string DuplicateUserCode = "Mã người dùng trùng lặp";
        public string DuplicateRoleCode = "Mã vai trò bị trùng lặp";
        public string DuplicateCode = "Mã bị trùng lặp";
    }

    public class InvalidBusiness
    {
        public string SharedDocumentFile = "Failed.Document is Shared To Another Person";
        public string FileExistFolder = "Failed.Documents Still Exist In This Folder";
    }

    public class SendingFileMessage
    {
        public string EmailConfigContentNotFound = "Email Config Content Not Found";
        public string EmptyEmail = "Please add your email before performing this function";
    }

    public class UserReviewMessage
    {
        public string  ExistenceOnDay = "Today You've reviewed already";
        public string ReviewYourSelf = "You can't review yourself";
    }
}