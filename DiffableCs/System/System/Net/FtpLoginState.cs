namespace System.Net;

internal enum FtpLoginState : byte
{
	NotLoggedIn = null,
	LoggedIn = null,
	LoggedInButNeedsRelogin = null,
	ReloginFailed = null,
}

