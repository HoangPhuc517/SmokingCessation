namespace SmokingCessation.Domain.Store
{
	public static class ErrorMessages
	{
		#region Login Error
		public const string ErrorMessageIncorrectEmail = "Email đã nhập không đúng.";
		public const string ErrorMessageIncorrectPassword = "Mật khẩu đã nhập không đúng.";
		public const string ErrorMessageUserDeleted = "Tài khoản đã bị xóa.";
		public const string ErrorMessageUserIsUnactive = "Tài khoản đã bị ban.";
		#endregion

		#region Create Object Error
		public const string ErrorMessageServiceTypeExisted = "This service type is existed.";
		#endregion

		#region Business Error
		public const string ErrorMessageBusinessNotFound = "This business is not found.";
		#endregion

		#region Register Error
		public const string ErrorMessagePhoneRequired = "Vui lòng điền số điện thoại.";
		public const string ErrorMessageEmailRequired = "Vui lòng điền email.";
		public const string ErrorMessagePasswordRequired = "Vui lòng điền mật khẩu.";
		public const string ErrorMessageFirstNameRequired = "Vui lòng điền họ.";
		public const string ErrorMessageLastNameRequired = "Vui lòng điền tên.";
		public const string ErrorMessageInvalidPhoneFormat = "Số điện thoại phải bắt đầu bằng 0 và phải từ 10 đến 11 số.";
		public const string ErrorMessageInvalidEmailFormat = "Định dạng email không hợp lệ.";
		public const string ErrorMessageInvalidNameLength = "Ít nhất 2 chữ cái và nhiều nhất 50 chữ cái.";
		public const string ErrorMessageEmailTaken = "Email này đã được sử dụng.";
		public const string ErrorMessageWeakPassword = "Mật khẩu quá yếu. Ít nhất 8 ký tự và nhiều nhất 50 ký tự gồm chữ in hoa, chữ in thường, ký tự đặc biệt và chữ số.";
		#endregion

		public const string ErrorMessageCollectionName = "Tên bộ sưu tập đã tồn tại, vui lòng nhập tên khác.";
		public const string ErrorMessageExistedBookmark = "Đã tồn tại doanh nghiệp này trong bộ sưu tập.";
		public const string ErrorMessageNotFound = "Dữ liệu không tồn tại hoặc đã bị xóa.";
		public const string ErrorMessageDataRetrievel = "Có lỗi xảy ra khi truy vấn.";
		public const string ErrorMessageNothingChange = "Không có gì thay đổi.";
		public const string ErrorMessageNoPermission = "Bạn không có quyền truy cập vào tài nguyên này.";
		public const string ErrorMessageUserNotFound = "Tài khoản không tồn tại.";
		public const string ErrorMessageUnauthorized = "Bạn chưa đăng nhập.";
		public const string ErrorMessagePhoneTaken = "Số điện thoại này đã được sử dụng.";
		public const string ErrorMessageInvalidAddress = "Địa chỉ không hợp lệ.";
		public const string ErrorMessageInvalidFormatDate = "Định dạng ngày không hợp lệ.";
		public const string ErrorMessageInvalidEmail = "Email chưa được xác thực.";
		public const string ErrorMessageEmailConfirmed = "Email đã được xác thực rồi.";
		public const string ErrorMessageResetPasswordError = "Lỗi xảy ra khi đổi lại mật khẩu.";
		public const string ErrorMessageEmailConfirmationError = "Lỗi xảy ra khi xác thực email của bạn.";
		public const string ErrorMessageInvalidToken = "Token không hợp lệ.";
		public const string ErrorMessageMissingClaims = "Token thiếu claims.";
		public const string ErrorMessageRoleAssignmentFailed = "Lỗi xảy ra khi phân quyền người dùng.";
		public const string ErrorMessageInvalidDateRange = "Ngày bắt đầu phải trước ngày kết thúc.";
		public const string ErrorMessageValidationFailed = "Thông tin không hợp lệ. Vui lòng kiểm tra lại.";
		public const string ErrorMessageFileNotFound = "Không thể tìm thấy file.";
		public const string ErrorMessageImageNotFound = "Không thể tìm thấy hình ảnh.";
		public const string ErrorMessageInvalidRating = "Đánh giá phải từu 1 đến 5 sao.";
		public const string ErrorMessageInvalidBusinessName = "Tên doanh nghiệp không thể trống.";
		public const string ErrorMessageInvalidBusinessNameFormat = "Tên doanh nghiệp có ký tự không phù hợp.";
		public const string ErrorMessageInvalidBusinessDescription = "Mô tả doanh nghiệp không được trống.";
		public const string ErrorMessageInvalidFileType = "Kiểu file này không được hỗ trợ.";
		public const string ErrorMessageTransactionNotFound = "Không tìm thấy giao dịch.";
		public const string ErrorMessageCantNotUpdateSchedule = "Lịch trình này không được phép chỉnh sửa.";
		public const string ErrorMessageIncorrectConfirm = "Mật khẩu xác nhận không khớp.";

        #region Create Object Error
        public const string ErrorMessageCreateObject = "An error occurred while creating.";
        public const string ErrorMessageUpdateObject = "An error occurred while updating.";
        public const string ErrorMessageDeleteObject = "An error occurred while deleting.";
        public const string ErrorMessageGetObject = "An error occurred while retrieving the object.";
        public const string ErrorMessageGetObjects = "An error occurred while retrieving the objects.";
        public const string ErrorMessageObjectNull = "Object cannot be null.";
        public const string ErrorMessageObjectNotFound = "Object not found.";
		public const string ErrorMessageObjectAlreadyExists = "Object already exists.";
        #endregion


		public const string ErrorMessageForbidden = "Bạn không được phép chỉnh sửa dữ liệu này.";
    }
}
