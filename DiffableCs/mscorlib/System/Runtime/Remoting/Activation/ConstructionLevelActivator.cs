namespace System.Runtime.Remoting.Activation;

internal class ConstructionLevelActivator : T
{

	public IActivator NextActivator
	{
		 get { } //Length: 8
	}

	public ConstructionLevelActivator() { }

	public IConstructionReturnMessage Activate(IConstructionCallMessage msg) { }

	public IActivator get_NextActivator() { }

}

