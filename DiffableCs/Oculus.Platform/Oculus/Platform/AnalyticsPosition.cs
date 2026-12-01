namespace Oculus.Platform;

public class AnalyticsPosition
{
	public float X; //Field offset: 0x10
	public float Y; //Field offset: 0x14
	public float Z; //Field offset: 0x18

	public AnalyticsPosition() { }

	protected override void Finalize() { }

	public void SetX(float value) { }

	public void SetY(float value) { }

	public void SetZ(float value) { }

	public string ToJson() { }

}

