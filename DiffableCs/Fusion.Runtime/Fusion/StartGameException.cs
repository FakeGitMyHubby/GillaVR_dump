namespace Fusion;

internal class StartGameException : Exception
{
	private ShutdownReason <ShutdownReason>k__BackingField; //Field offset: 0x8C

	public ShutdownReason ShutdownReason
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	internal StartGameException(ShutdownReason shutdownReason = null, string customMsg = null) { }

	public ShutdownReason get_ShutdownReason() { }

	internal void set_ShutdownReason(ShutdownReason value) { }

	public override string ToString() { }

}

