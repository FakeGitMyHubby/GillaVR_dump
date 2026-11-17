namespace System.Runtime.Remoting.Contexts;

internal class CrossContextChannel : T
{
	private class DynamicPropertyReg
	{
		public IDynamicProperty Property; //Field offset: 0x10
		public IDynamicMessageSink Sink; //Field offset: 0x18

		public DynamicPropertyReg() { }

	}


	public CrossContextChannel() { }

	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	public IMessage SyncProcessMessage(IMessage msg) { }

}

