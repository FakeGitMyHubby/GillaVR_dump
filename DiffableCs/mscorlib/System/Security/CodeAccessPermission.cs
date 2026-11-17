namespace System.Security;

[ComVisible(True)]
[MonoTODO("CAS support is experimental (and unsupported).")]
public abstract class CodeAccessPermission : T, T
{

	protected CodeAccessPermission() { }

	internal static PermissionState CheckPermissionState(PermissionState state, bool allowUnrestricted) { }

	public abstract IPermission Copy() { }

	[Conditional("MONO_FEATURE_CAS")]
	public void Demand() { }

	[ComVisible(False)]
	public override bool Equals(object obj) { }

	public abstract void FromXml(SecurityElement elem) { }

	[ComVisible(False)]
	public override int GetHashCode() { }

	public abstract IPermission Intersect(IPermission target) { }

	public abstract bool IsSubsetOf(IPermission target) { }

	private void System.Security.IPermission.Demand() { }

	public override string ToString() { }

	public abstract SecurityElement ToXml() { }

	public virtual IPermission Union(IPermission other) { }

}

