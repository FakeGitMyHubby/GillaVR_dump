namespace UnityEngine;

public class Logger : T, JobParallelForBatchProducer<ProbesUpdateJob>
{
	private ILogHandler <logHandler>k__BackingField; //Field offset: 0x10
	private bool <logEnabled>k__BackingField; //Field offset: 0x18
	private LogType <filterLogType>k__BackingField; //Field offset: 0x1C

	public LogType filterLogType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool logEnabled
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ILogHandler logHandler
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Logger(ILogHandler logHandler) { }

	public LogType get_filterLogType() { }

	public bool get_logEnabled() { }

	public ILogHandler get_logHandler() { }

	private static string GetString(object message) { }

	public bool IsLogTypeAllowed(LogType logType) { }

	public void Log(LogType logType, object message) { }

	public void Log(LogType logType, object message, Object context) { }

	public void LogError(string tag, object message) { }

	public void LogException(Exception exception, Object context) { }

	public void LogFormat(LogType logType, string format, object[] args) { }

	public void LogFormat(LogType logType, Object context, string format, object[] args) { }

	public void set_filterLogType(LogType value) { }

	public void set_logEnabled(bool value) { }

	public void set_logHandler(ILogHandler value) { }

}

