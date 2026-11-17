namespace Fusion;

internal class StartGameException : Exception
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private ShutdownReason <ShutdownReason>k__BackingField; //Field offset: 0x8C

	public ShutdownReason ShutdownReason
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal StartGameException(ShutdownReason shutdownReason = null, string customMsg = null) { }

	[CompilerGenerated]
	public ShutdownReason get_ShutdownReason() { }

	[CompilerGenerated]
	internal void set_ShutdownReason(ShutdownReason value) { }

	public override string ToString() { }

}

