namespace System.Runtime.Remoting.Messaging;

internal class ServerContextTerminatorSink : IDictionary<string, object>
{

	public ServerContextTerminatorSink() { }

	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	public IMessage SyncProcessMessage(IMessage msg) { }

}

