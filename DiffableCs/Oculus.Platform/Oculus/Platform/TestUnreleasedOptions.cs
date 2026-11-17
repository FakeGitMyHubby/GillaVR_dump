namespace Oculus.Platform;

[Preserve]
public class TestUnreleasedOptions
{
	[JsonProperty("test_property")]
	[Preserve]
	public uint TestProperty; //Field offset: 0x10

	[Preserve]
	public TestUnreleasedOptions() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetTestProperty(uint value) { }

	public string ToJson() { }

}

