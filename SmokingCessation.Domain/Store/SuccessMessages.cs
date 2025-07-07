using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.Store
{
	public static class SuccessMessages
	{
		public const string SuccessMessageTaskCompleted = "Thành công";
		public const string SuccessMessageLogin = "Đăng nhập thành công.";
		public const string SuccessMessageRegister = "Tài khoản đã được tạo.";
		public const string SuccessMessageConfirmEmail = "Email đã được xác thực.";
		public const string SuccessMessageCreate = "Tạo thành công.";
		public const string SuccessMessageResetPassword = "Mật khẩu của bạn đã đổi thành công";
		public const string SuccessMessagePasswordResetLinkSent = "Đường dẫn thay mật khẩu đã được gửi vào email của bạn.";


        #region Object message
        public const string SuccessMessageObjectCreated = "Đối tượng đã được tạo thành công.";
        public const string SuccessMessageObjectUpdated = "Đối tượng đã được cập nhật thành công.";
        public const string SuccessMessageObjectDeleted = "Đối tượng đã được xóa thành công.";
        public const string SuccessMessageObjectRetrieved = "Đối tượng đã được lấy thành công.";
        #endregion
    }
}