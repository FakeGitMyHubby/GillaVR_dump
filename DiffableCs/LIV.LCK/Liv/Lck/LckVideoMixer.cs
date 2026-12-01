namespace Liv.Lck;

internal class LckVideoMixer : T, List<Vector2>, T, List<Vector2>
{
	private ILckCamera _activeCamera; //Field offset: 0x10
	private readonly ILckEventBus _eventBus; //Field offset: 0x18
	private readonly ILckTelemetryClient _telemetryClient; //Field offset: 0x20
	private bool _hasLoggedResolutionError; //Field offset: 0x28
	private RenderTexture <CameraTrackTexture>k__BackingField; //Field offset: 0x30

	public RenderTexture CameraTrackTexture
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public LckVideoMixer(ILckOutputConfigurer outputConfigurer, ILckEventBus eventBus, ILckTelemetryClient telemetryClient) { }

	public LckResult ActivateCameraById(string cameraId, string monitorId = null) { }

	public void Dispose() { }

	public RenderTexture get_CameraTrackTexture() { }

	public LckResult<ILckCamera> GetActiveCamera() { }

	private void InitCameraTexture(CameraResolutionDescriptor resolution) { }

	private static RenderTexture InitializeTargetRenderTexture(CameraResolutionDescriptor cameraResolutionDescriptor) { }

	private void OnCameraRegistered(ILckCamera camera) { }

	private void OnCameraUnregistered(ILckCamera camera) { }

	private void OnResolutionChanged(CameraResolutionChangedEvent cameraResolutionChangedEvent) { }

	private void ReleaseCameraTrackTextures() { }

	private void set_CameraTrackTexture(RenderTexture value) { }

	public LckResult StopActiveCamera() { }

	private void TriggerActiveCameraChangedEvent(LckResult<ILckCamera> result) { }

	private void TriggerActiveCameraChangedEvent() { }

	private LckResult UpdateMonitorTexture(string monitorId) { }

	private void UpdateTextureResolution(CameraResolutionDescriptor resolution) { }

}

