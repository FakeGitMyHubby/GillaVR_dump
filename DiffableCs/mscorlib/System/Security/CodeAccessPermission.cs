namespace System.Security;

public abstract class CodeAccessPermission : T, IConstructor<ResolvedStyleAccess>
{

	protected CodeAccessPermission() { }

	internal static PermissionState CheckPermissionState(PermissionState state, bool allowUnrestricted) { }

	public abstract IPermission Copy() { }

	public void Demand() { }

	public override bool Equals(object obj) { }

	public abstract void FromXml(SecurityElement elem) { }

	public override int GetHashCode() { }

	public abstract IPermission Intersect(IPermission target) { }

	public abstract bool IsSubsetOf(IPermission target) { }

	private void System.Security.IPermission.Demand() { }

	public override string ToString() { }

	public abstract SecurityElement ToXml() { }

	public virtual IPermission Union(IPermission other) { }

}

