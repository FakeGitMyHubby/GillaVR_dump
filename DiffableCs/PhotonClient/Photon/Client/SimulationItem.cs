namespace Photon.Client;

internal class SimulationItem
{
	internal readonly Stopwatch stopw; //Field offset: 0x10
	public int TimeToExecute; //Field offset: 0x18
	public byte[] DelayedData; //Field offset: 0x20
	private int <Delay>k__BackingField; //Field offset: 0x28

	public int Delay
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public SimulationItem() { }

	public int get_Delay() { }

	internal void set_Delay(int value) { }

}

