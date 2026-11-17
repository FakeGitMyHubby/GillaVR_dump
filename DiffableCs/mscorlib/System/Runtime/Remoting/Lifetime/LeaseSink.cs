namespace System.Runtime.Remoting.Lifetime;

internal class LeaseSink : T
{
	private IMessageSink _nextSink; //Field offset: 0x10

	public LeaseSink(IMessageSink nextSink) { }

	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	private void RenewLease(IMessage msg) { }

	public IMessage SyncProcessMessage(IMessage msg) { }

}

