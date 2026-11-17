namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class MaxFloatParameter : FloatParameter
{
	public float max; //Field offset: 0x18

	public override float value
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public MaxFloatParameter(float value, float max, bool overrideState = null) { }

	public override float get_value() { }

	public override void set_value(float value) { }

}

