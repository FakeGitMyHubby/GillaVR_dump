namespace System.Runtime.Remoting.Activation;

internal class RemoteActivationAttribute : Attribute, T
{
	private IList _contextProperties; //Field offset: 0x10

	public RemoteActivationAttribute(IList contextProperties) { }

	public void GetPropertiesForNewContext(IConstructionCallMessage ctor) { }

	public bool IsContextOK(Context ctx, IConstructionCallMessage ctor) { }

}

