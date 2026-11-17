namespace UnityEngine;

public class Logger : Action<int, int, int>, T
{
	[CompilerGenerated]
	private ILogHandler <logHandler>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <logEnabled>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private LogType <filterLogType>k__BackingField; //Field offset: 0x1C

	public LogType filterLogType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool logEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ILogHandler logHandler
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Logger(ILogHandler logHandler) { }

	[CompilerGenerated]
	public LogType get_filterLogType() { }

	[CompilerGenerated]
	public bool get_logEnabled() { }

	[CompilerGenerated]
	public ILogHandler get_logHandler() { }

	private static string GetString(object message) { }

	public bool IsLogTypeAllowed(LogType logType) { }

	public void Log(LogType logType, object message) { }

	public void Log(LogType logType, object message, Object context) { }

	public void LogError(string tag, object message) { }

	public void LogException(Exception exception, Object context) { }

	public void LogFormat(LogType logType, string format, object[] args) { }

	public void LogFormat(LogType logType, Object context, string format, object[] args) { }

	[CompilerGenerated]
	public void set_filterLogType(LogType value) { }

	[CompilerGenerated]
	public void set_logEnabled(bool value) { }

	[CompilerGenerated]
	public void set_logHandler(ILogHandler value) { }

}

