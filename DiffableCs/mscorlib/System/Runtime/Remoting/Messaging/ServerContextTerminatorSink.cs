namespace System.Runtime.Remoting.Messaging;

internal class ServerContextTerminatorSink : TValue
{

	public ServerContextTerminatorSink() { }

	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	public IMessage SyncProcessMessage(IMessage msg) { }

}

