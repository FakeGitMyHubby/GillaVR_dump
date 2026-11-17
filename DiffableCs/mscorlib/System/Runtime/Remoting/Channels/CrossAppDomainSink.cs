namespace System.Runtime.Remoting.Channels;

[MonoTODO("Handle domain unloading?")]
internal class CrossAppDomainSink : T
{
	private class ContextRestoreSink : T1
	{
		private IMessageSink _next; //Field offset: 0x10
		private Context _context; //Field offset: 0x18
		private IMessage _call; //Field offset: 0x20

		public ContextRestoreSink(IMessageSink next, Context context, IMessage call) { }

		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

		public IMessage SyncProcessMessage(IMessage msg) { }

	}

	private static Hashtable s_sinks; //Field offset: 0x0
	private static MethodInfo processMessageMethod; //Field offset: 0x8
	private int _domainID; //Field offset: 0x10

	internal int TargetDomainId
	{
		 get { } //Length: 8
	}

	private static CrossAppDomainSink() { }

	internal CrossAppDomainSink(int domainID) { }

	[CompilerGenerated]
	private void <AsyncProcessMessage>b__10_0(object data) { }

	public virtual IMessageCtrl AsyncProcessMessage(IMessage reqMsg, IMessageSink replySink) { }

	internal int get_TargetDomainId() { }

	internal static CrossAppDomainSink GetSink(int domainID) { }

	private static ProcessMessageRes ProcessMessageInDomain(byte[] arrRequest, CADMethodCallMessage cadMsg) { }

	public void SendAsyncMessage(object data) { }

	public virtual IMessage SyncProcessMessage(IMessage msgRequest) { }

}

