namespace System.Runtime.Remoting.Activation;

internal class RemoteActivator : MarshalByRefObject, IDictionary<TKey, TValue>
{

	public IActivator NextActivator
	{
		 get { } //Length: 56
	}

	public IConstructionReturnMessage Activate(IConstructionCallMessage msg) { }

	public IActivator get_NextActivator() { }

}

