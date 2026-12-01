namespace Fusion;

public sealed class RenderAttribute : Attribute
{
	private RenderTimeframe <Timeframe>k__BackingField; //Field offset: 0x10
	private RenderSource <Source>k__BackingField; //Field offset: 0x14
	private string <Method>k__BackingField; //Field offset: 0x18

	public string Method
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RenderSource Source
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RenderTimeframe Timeframe
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RenderAttribute() { }

	public RenderAttribute(RenderTimeframe timeframe, RenderSource source) { }

	public string get_Method() { }

	public RenderSource get_Source() { }

	public RenderTimeframe get_Timeframe() { }

	public void set_Method(string value) { }

	public void set_Source(RenderSource value) { }

	public void set_Timeframe(RenderTimeframe value) { }

}

