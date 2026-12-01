namespace System.Net;

public sealed class DnsPermission : CodeAccessPermission, IEquatable<T>
{

	public DnsPermission(PermissionState state) { }

	public override IPermission Copy() { }

	public override void FromXml(SecurityElement securityElement) { }

	public override IPermission Intersect(IPermission target) { }

	public override bool IsSubsetOf(IPermission target) { }

	public bool IsUnrestricted() { }

	public override SecurityElement ToXml() { }

}

