namespace System.Runtime.Remoting.Activation;

internal class AppDomainLevelActivator : IDictionary<TKey, TValue>
{
	private string _activationUrl; //Field offset: 0x10
	private IActivator _next; //Field offset: 0x18

	public IActivator NextActivator
	{
		 get { } //Length: 8
	}

	public AppDomainLevelActivator(string activationUrl, IActivator next) { }

	public IConstructionReturnMessage Activate(IConstructionCallMessage ctorCall) { }

	public IActivator get_NextActivator() { }

}

