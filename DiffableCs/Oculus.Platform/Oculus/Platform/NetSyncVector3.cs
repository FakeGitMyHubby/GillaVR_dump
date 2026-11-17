namespace Oculus.Platform;

[Preserve]
public class NetSyncVector3
{
	[JsonProperty("x")]
	[Preserve]
	public float X; //Field offset: 0x10
	[JsonProperty("y")]
	[Preserve]
	public float Y; //Field offset: 0x14
	[JsonProperty("z")]
	[Preserve]
	public float Z; //Field offset: 0x18

	[Preserve]
	public NetSyncVector3() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetX(float value) { }

	[Preserve]
	public void SetY(float value) { }

	[Preserve]
	public void SetZ(float value) { }

	public string ToJson() { }

}

