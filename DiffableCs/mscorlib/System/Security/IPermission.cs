namespace System.Security;

public interface IPermission : T
{

	public void Demand() { }

	public bool IsSubsetOf(IPermission target) { }

}

