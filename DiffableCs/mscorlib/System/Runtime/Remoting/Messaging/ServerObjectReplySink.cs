namespace System.Runtime.Remoting.Messaging;

internal class ServerObjectReplySink : IDictionary<string, ReflectionMember>
{
	private IMessageSink _replySink; //Field offset: 0x10
	private ServerIdentity _identity; //Field offset: 0x18

	public ServerObjectReplySink(ServerIdentity identity, IMessageSink replySink) { }

	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	public IMessage SyncProcessMessage(IMessage msg) { }

}

