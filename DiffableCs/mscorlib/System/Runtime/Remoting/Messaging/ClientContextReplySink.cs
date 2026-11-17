namespace System.Runtime.Remoting.Messaging;

internal class ClientContextReplySink : T
{
	private IMessageSink _replySink; //Field offset: 0x10
	private Context _context; //Field offset: 0x18

	public ClientContextReplySink(Context ctx, IMessageSink replySink) { }

	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	public IMessage SyncProcessMessage(IMessage msg) { }

}

