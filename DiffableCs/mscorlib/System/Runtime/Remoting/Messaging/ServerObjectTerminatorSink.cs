namespace System.Runtime.Remoting.Messaging;

internal class ServerObjectTerminatorSink : T
{
	private IMessageSink _nextSink; //Field offset: 0x10

	public ServerObjectTerminatorSink(IMessageSink nextSink) { }

	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	public IMessage SyncProcessMessage(IMessage msg) { }

}

