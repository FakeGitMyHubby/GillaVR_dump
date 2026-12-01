namespace System.Runtime.Remoting.Messaging;

internal class ClientContextTerminatorSink : IDictionary<TKey, TValue>
{
	private Context _context; //Field offset: 0x10

	public ClientContextTerminatorSink(Context ctx) { }

	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	public IMessage SyncProcessMessage(IMessage msg) { }

}

