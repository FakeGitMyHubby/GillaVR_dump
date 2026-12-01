namespace System.Security;

public interface IPermission : IConstructor<RectInt>
{

	public void Demand() { }

	public bool IsSubsetOf(IPermission target) { }

}

