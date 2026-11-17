namespace Photon.Voice.Unity;

public class Logger : IEnumerator<InternedString>
{
	[CompilerGenerated]
	private LogLevel <Level>k__BackingField; //Field offset: 0x10

	public LogLevel Level
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Logger(LogLevel level = null) { }

	[CompilerGenerated]
	public LogLevel get_Level() { }

	public void Log(LogLevel level, string fmt, object[] args) { }

	[CompilerGenerated]
	public void set_Level(LogLevel value) { }

}

