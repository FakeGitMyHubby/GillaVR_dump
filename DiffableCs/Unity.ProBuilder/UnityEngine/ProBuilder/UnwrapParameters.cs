namespace UnityEngine.ProBuilder;

public sealed class UnwrapParameters
{
	internal const float k_HardAngle = null; //Field offset: 0x0
	internal const float k_PackMargin = null; //Field offset: 0x0
	internal const float k_AngleError = null; //Field offset: 0x0
	internal const float k_AreaError = null; //Field offset: 0x0
	private float m_HardAngle; //Field offset: 0x10
	private float m_PackMargin; //Field offset: 0x14
	private float m_AngleError; //Field offset: 0x18
	private float m_AreaError; //Field offset: 0x1C

	public float angleError
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float areaError
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float hardAngle
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float packMargin
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public UnwrapParameters() { }

	public UnwrapParameters(UnwrapParameters other) { }

	public float get_angleError() { }

	public float get_areaError() { }

	public float get_hardAngle() { }

	public float get_packMargin() { }

	public void Reset() { }

	public void set_angleError(float value) { }

	public void set_areaError(float value) { }

	public void set_hardAngle(float value) { }

	public void set_packMargin(float value) { }

	public override string ToString() { }

}

