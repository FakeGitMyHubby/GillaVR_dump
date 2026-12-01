namespace Liv.Lck;

public class LckMonitor : MonoBehaviour, List<UpdateProperty>
{
	internal struct CaptureErrorEvent
	{
		private readonly LckCaptureError <Error>k__BackingField; //Field offset: 0x0

		public LckCaptureError Error
		{
			 get { } //Length: 12
		}

		public CaptureErrorEvent(LckCaptureError error) { }

		public LckCaptureError get_Error() { }

	}

	private LckMonitorRenderTextureSetDelegate OnRenderTextureSet; //Field offset: 0x20
	protected string _monitorId; //Field offset: 0x28

	public event LckMonitorRenderTextureSetDelegate OnRenderTextureSet
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public string MonitorId
	{
		 get { } //Length: 8
	}

	public LckMonitor() { }

	public void add_OnRenderTextureSet(LckMonitorRenderTextureSetDelegate value) { }

	public string get_MonitorId() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnEnable() { }

	public void remove_OnRenderTextureSet(LckMonitorRenderTextureSetDelegate value) { }

	public virtual void SetRenderTexture(RenderTexture renderTexture) { }

}

