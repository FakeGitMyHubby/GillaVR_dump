namespace System.Reflection;

public abstract class TypeInfo : Type, T
{

	public virtual IEnumerable<Type> ImplementedInterfaces
	{
		 get { } //Length: 16
	}

	protected TypeInfo() { }

	public virtual IEnumerable<Type> get_ImplementedInterfaces() { }

	private TypeInfo System.Reflection.IReflectableType.GetTypeInfo() { }

}

