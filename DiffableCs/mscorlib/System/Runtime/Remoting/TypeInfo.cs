namespace System.Runtime.Remoting;

internal class TypeInfo : T
{
	private string serverType; //Field offset: 0x10
	private string[] serverHierarchy; //Field offset: 0x18
	private string[] interfacesImplemented; //Field offset: 0x20

	public string TypeName
	{
		 get { } //Length: 8
	}

	public TypeInfo(Type type) { }

	public bool CanCastTo(Type fromType, object o) { }

	public string get_TypeName() { }

}

