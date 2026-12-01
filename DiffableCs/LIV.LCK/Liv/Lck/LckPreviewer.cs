namespace Liv.Lck;

internal class LckPreviewer : T, List<VectorImage>
{
	private readonly ILckVideoTextureProvider _videoTextureProvider; //Field offset: 0x10
	private readonly ILckEventBus _eventBus; //Field offset: 0x18
	private bool <IsPreviewActive>k__BackingField; //Field offset: 0x20

	public bool IsPreviewActive
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LckPreviewer(ILckVideoTextureProvider videoTextureProvider, ILckEventBus eventBus) { }

	public void Dispose() { }

	public bool get_IsPreviewActive() { }

	private void OnCameraTrackTextureChanged(ActiveCameraTrackTextureChangedEvent activeCameraTrackTextureChangedEvent) { }

	private void OnMonitorRegistered(ILckMonitor monitor) { }

	private static void OnMonitorUnregistered(ILckMonitor monitor) { }

	public void set_IsPreviewActive(bool value) { }

	private void SetMonitorRenderTexture(ILckMonitor monitor) { }

	private void SetMonitorTextureForAllMonitors() { }

}

