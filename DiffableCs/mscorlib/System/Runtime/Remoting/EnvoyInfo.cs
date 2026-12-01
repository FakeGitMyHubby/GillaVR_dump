namespace System.Runtime.Remoting;

internal class EnvoyInfo : IDictionaryPropertyBag<TKey, TValue, TDictionary>
{
	private IMessageSink envoySinks; //Field offset: 0x10

	public IMessageSink EnvoySinks
	{
		 get { } //Length: 8
	}

	public EnvoyInfo(IMessageSink sinks) { }

	public IMessageSink get_EnvoySinks() { }

}

