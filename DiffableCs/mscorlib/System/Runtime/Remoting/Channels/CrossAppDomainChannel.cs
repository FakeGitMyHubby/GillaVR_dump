namespace System.Runtime.Remoting.Channels;

internal class CrossAppDomainChannel : IDictionary<T, T>, T, IDictionary<K, V>
{
	private static object s_lock; //Field offset: 0x0

	public virtual object ChannelData
	{
		 get { } //Length: 100
	}

	public virtual string ChannelName
	{
		 get { } //Length: 64
	}

	public virtual int ChannelPriority
	{
		 get { } //Length: 8
	}

	private static CrossAppDomainChannel() { }

	public CrossAppDomainChannel() { }

	public virtual IMessageSink CreateMessageSink(string url, object data, out string uri) { }

	public virtual object get_ChannelData() { }

	public virtual string get_ChannelName() { }

	public virtual int get_ChannelPriority() { }

	internal static void RegisterCrossAppDomainChannel() { }

	public virtual void StartListening(object data) { }

}

