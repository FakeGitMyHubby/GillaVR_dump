namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class MaxIntParameter : IntParameter
{
	public int max; //Field offset: 0x18

	public override int value
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public MaxIntParameter(int value, int max, bool overrideState = null) { }

	public override int get_value() { }

	public override void set_value(int value) { }

}

