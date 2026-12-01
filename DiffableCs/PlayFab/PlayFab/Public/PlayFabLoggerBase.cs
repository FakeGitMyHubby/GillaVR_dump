namespace PlayFab.Public;

public abstract class PlayFabLoggerBase : IObservable<TResult>
{
	private sealed class <>c__DisplayClass35_0
	{
		public FieldInfo fieldInfo; //Field offset: 0x10

		public <>c__DisplayClass35_0() { }

		internal void <GetSetMethodByReflection>b__0(object source, object value) { }

	}

	private static readonly StringBuilder Sb; //Field offset: 0x0
	private const int LOG_CACHE_INTERVAL_MS = null; //Field offset: 0x0
	private static readonly TimeSpan _threadKillTimeout; //Field offset: 0x8
	private readonly Queue<string> LogMessageQueue; //Field offset: 0x10
	private Thread _writeLogThread; //Field offset: 0x18
	private readonly object _threadLock; //Field offset: 0x20
	private DateTime _threadKillTime; //Field offset: 0x28
	private bool _isApplicationPlaying; //Field offset: 0x30
	private int _pendingLogsCount; //Field offset: 0x34
	private IPAddress <ip>k__BackingField; //Field offset: 0x38
	private int <port>k__BackingField; //Field offset: 0x40
	private string <url>k__BackingField; //Field offset: 0x48

	public IPAddress ip
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int port
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string url
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static PlayFabLoggerBase() { }

	protected PlayFabLoggerBase() { }

	private void ActivateThreadWorker() { }

	protected abstract void BeginUploadLog() { }

	protected abstract void EndUploadLog() { }

	public IPAddress get_ip() { }

	public int get_port() { }

	public string get_url() { }

	private void HandleUnityLog(string message, string stacktrace, LogType type) { }

	public virtual void OnDestroy() { }

	public virtual void OnDisable() { }

	public virtual void OnEnable() { }

	private IEnumerator RegisterLogger() { }

	public void set_ip(IPAddress value) { }

	public void set_port(int value) { }

	public void set_url(string value) { }

	protected abstract void UploadLog(string message) { }

	private void WriteLogThreadWorker() { }

}

