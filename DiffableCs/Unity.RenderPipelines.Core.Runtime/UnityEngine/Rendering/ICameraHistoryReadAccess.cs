namespace UnityEngine.Rendering;

public interface ICameraHistoryReadAccess
{
	private struct <>c__DisplayClass52_0
	{
		public Camera camera; //Field offset: 0x0

	}


	public event HistoryRequestDelegate OnGatherHistoryRequests
	{
		 add { } //Length: 0
		 remove { } //Length: 0
	}

	public void add_OnGatherHistoryRequests(HistoryRequestDelegate value) { }

	public Type GetHistoryForRead() { }

	public void remove_OnGatherHistoryRequests(HistoryRequestDelegate value) { }

}

