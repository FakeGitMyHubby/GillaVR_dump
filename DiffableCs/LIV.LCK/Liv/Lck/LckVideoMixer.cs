namespace Liv.Lck;

internal class LckVideoMixer : IComparable<InstanceHandle>, T, IComparable<short>, T
{
	private ILckCamera _activeCamera; //Field offset: 0x10
	private readonly ILckEventBus _eventBus; //Field offset: 0x18
	private readonly ILckTelemetryClient _telemetryClient; //Field offset: 0x20
	private bool _hasLoggedResolutionError; //Field offset: 0x28
	[CompilerGenerated]
	private RenderTexture <CameraTrackTexture>k__BackingField; //Field offset: 0x30

	public RenderTexture CameraTrackTexture
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Preserve]
	public LckVideoMixer(ILckOutputConfigurer outputConfigurer, ILckEventBus eventBus, ILckTelemetryClient telemetryClient) { }

	public LckResult ActivateCameraById(string cameraId, string monitorId = null) { }

	public void Dispose() { }

	[CompilerGenerated]
	public RenderTexture get_CameraTrackTexture() { }

	public LckResult<ILckCamera> GetActiveCamera() { }

	private void InitCameraTexture(CameraResolutionDescriptor resolution) { }

	private static RenderTexture InitializeTargetRenderTexture(CameraResolutionDescriptor cameraResolutionDescriptor) { }

	private void OnCameraRegistered(ILckCamera camera) { }

	private void OnCameraUnregistered(ILckCamera camera) { }

	private void OnResolutionChanged(CameraResolutionChangedEvent cameraResolutionChangedEvent) { }

	private void ReleaseCameraTrackTextures() { }

	[CompilerGenerated]
	private void set_CameraTrackTexture(RenderTexture value) { }

	public LckResult StopActiveCamera() { }

	private void TriggerActiveCameraChangedEvent(LckResult<ILckCamera> result) { }

	private void TriggerActiveCameraChangedEvent() { }

	private LckResult UpdateMonitorTexture(string monitorId) { }

	private void UpdateTextureResolution(CameraResolutionDescriptor resolution) { }

}

