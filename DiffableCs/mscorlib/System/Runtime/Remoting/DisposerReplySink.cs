namespace System.Runtime.Remoting;

internal class DisposerReplySink : IDictionary<TKey, TValue>
{
	private IMessageSink _next; //Field offset: 0x10
	private IDisposable _disposable; //Field offset: 0x18

	public DisposerReplySink(IMessageSink next, IDisposable disposable) { }

	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	public IMessage SyncProcessMessage(IMessage msg) { }

}

