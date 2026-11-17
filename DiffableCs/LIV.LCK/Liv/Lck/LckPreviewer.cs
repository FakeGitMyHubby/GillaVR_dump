namespace Liv.Lck;

internal class LckPreviewer : IComparable<NetworkId>, T
{
	private readonly ILckVideoTextureProvider _videoTextureProvider; //Field offset: 0x10
	private readonly ILckEventBus _eventBus; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsPreviewActive>k__BackingField; //Field offset: 0x20

	public bool IsPreviewActive
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Preserve]
	public LckPreviewer(ILckVideoTextureProvider videoTextureProvider, ILckEventBus eventBus) { }

	public void Dispose() { }

	[CompilerGenerated]
	public bool get_IsPreviewActive() { }

	private void OnCameraTrackTextureChanged(ActiveCameraTrackTextureChangedEvent activeCameraTrackTextureChangedEvent) { }

	private void OnMonitorRegistered(ILckMonitor monitor) { }

	private static void OnMonitorUnregistered(ILckMonitor monitor) { }

	[CompilerGenerated]
	public void set_IsPreviewActive(bool value) { }

	private void SetMonitorRenderTexture(ILckMonitor monitor) { }

	private void SetMonitorTextureForAllMonitors() { }

}

