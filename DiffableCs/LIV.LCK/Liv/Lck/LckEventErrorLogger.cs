namespace Liv.Lck;

internal class LckEventErrorLogger : List<TitleNewsItem>
{
	public enum AudioClip : int
	{
		RecordingStart = null,
		RecordingSaved = null,
		ClickDown = null,
		ClickUp = null,
		HoverSound = null,
		CameraShutterSound = null,
		ScreenshotBeepSound = null,
		StreamingStarted = null,
		StreamingStopped = null,
	}

	private readonly ILckEventBus _eventBus; //Field offset: 0x10
	private readonly Action<ILckResult> _logAction; //Field offset: 0x18
	private readonly List<IDisposable> _subscriptions; //Field offset: 0x20

	public LckEventErrorLogger(ILckEventBus eventBus, Action<ILckResult> logAction) { }

	public void Dispose() { }

	public void Monitor() { }

	private void OnEventReceived(TEvent evt) { }

}

