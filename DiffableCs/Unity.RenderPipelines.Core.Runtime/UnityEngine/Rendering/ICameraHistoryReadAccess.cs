namespace UnityEngine.Rendering;

public interface ICameraHistoryReadAccess
{
	[CompilerGenerated]
	private struct <>c__DisplayClass52_0
	{
		public Camera camera; //Field offset: 0x0

	}


	public event HistoryRequestDelegate OnGatherHistoryRequests
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnGatherHistoryRequests(HistoryRequestDelegate value) { }

	public Type GetHistoryForRead() { }

	[CompilerGenerated]
	public void remove_OnGatherHistoryRequests(HistoryRequestDelegate value) { }

}

