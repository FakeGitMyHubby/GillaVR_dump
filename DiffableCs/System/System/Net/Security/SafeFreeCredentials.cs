namespace System.Net.Security;

internal abstract class SafeFreeCredentials : SafeHandle
{

	protected SafeFreeCredentials(nint handle, bool ownsHandle) { }

}

