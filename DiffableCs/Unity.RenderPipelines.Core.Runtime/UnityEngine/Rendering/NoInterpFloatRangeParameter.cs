namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class NoInterpFloatRangeParameter
{
	public float min; //Field offset: 0x1C
	public float max; //Field offset: 0x20

	public override Vector2 value
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public NoInterpFloatRangeParameter(Vector2 value, float min, float max, bool overrideState = null) { }

	public override Vector2 get_value() { }

	public override void set_value(Vector2 value) { }

}

