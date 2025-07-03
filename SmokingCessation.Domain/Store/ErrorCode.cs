namespace SmokingCessation.Domain.Store
{
	public static class ErrorCode
	{
		// User / Authentication
		public const int ErrorCodeUserNotFound = 1001;
		public const int ErrorCodeInvalidCredentials = 1002;
		public const int ErrorCodeUserLockedOut = 1003;
		public const int ErrorCodeEmailAlreadyRegistered = 1004;
		public const int ErrorCodePasswordTooWeak = 1005;
		public const int ErrorCodeWrongEmail = 1006;
		public const int ErrorCodeWrongPassword = 1007;

		// Payment
		public const int ErrorCodePaymentFailed = 2001;
		public const int ErrorCodeInsufficientBalance = 2002;
	}
}
