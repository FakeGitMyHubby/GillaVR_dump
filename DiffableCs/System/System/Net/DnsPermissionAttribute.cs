namespace System.Net;

public sealed class DnsPermissionAttribute : CodeAccessSecurityAttribute
{

	public DnsPermissionAttribute(SecurityAction action) { }

	public override IPermission CreatePermission() { }

}

