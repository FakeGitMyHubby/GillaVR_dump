namespace System.Net;

[Flags]
public enum AuthenticationSchemes : int
{
	None = null,
	Digest = null,
	Negotiate = null,
	Ntlm = null,
	Basic = null,
	Anonymous = null,
	IntegratedWindowsAuthentication = null,
}

