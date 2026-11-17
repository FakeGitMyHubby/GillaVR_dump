namespace Liv.Lck.Recorder;

internal interface ILckRecorder : T, IDictionary<TKey, TValue>
{

	public LckResult<TimeSpan> GetRecordingDuration() { }

	public LckResult<bool> IsRecording() { }

	public LckResult PauseRecording() { }

	public LckResult ResumeRecording() { }

	public void SetLogLevel(LogLevel logLevel) { }

	public LckResult StartRecording() { }

	public LckResult StopRecording(StopReason stopReason) { }

}

