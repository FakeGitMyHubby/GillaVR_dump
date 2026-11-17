namespace Fusion;

internal struct ServerTimeProviderSettings
{
	public double SimDeltaTime; //Field offset: 0x0
	public double MinimumInputDelayRaw; //Field offset: 0x8
	public Unit MinimumInputDelayUnit; //Field offset: 0x10

	public double MinimumInputDelay
	{
		[IsReadOnly]
		 get { } //Length: 124
	}

	public static ServerTimeProviderSettings Default() { }

	[IsReadOnly]
	public double get_MinimumInputDelay() { }

}

