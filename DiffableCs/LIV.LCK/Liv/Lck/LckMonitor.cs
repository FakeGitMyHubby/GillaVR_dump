namespace Liv.Lck;

public class LckMonitor : MonoBehaviour, T
{
	internal struct CaptureErrorEvent
	{
		[CompilerGenerated]
		private readonly LckCaptureError <Error>k__BackingField; //Field offset: 0x0

		public LckCaptureError Error
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 12
		}

		public CaptureErrorEvent(LckCaptureError error) { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckCaptureError get_Error() { }

	}

	[CompilerGenerated]
	private LckMonitorRenderTextureSetDelegate OnRenderTextureSet; //Field offset: 0x20
	[SerializeField]
	protected string _monitorId; //Field offset: 0x28

	public event LckMonitorRenderTextureSetDelegate OnRenderTextureSet
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public string MonitorId
	{
		 get { } //Length: 8
	}

	public LckMonitor() { }

	[CompilerGenerated]
	public void add_OnRenderTextureSet(LckMonitorRenderTextureSetDelegate value) { }

	public string get_MonitorId() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnRenderTextureSet(LckMonitorRenderTextureSetDelegate value) { }

	public virtual void SetRenderTexture(RenderTexture renderTexture) { }

}

