namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class NoInterpMinIntParameter
{
	public int min; //Field offset: 0x18

	public override int value
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public NoInterpMinIntParameter(int value, int min, bool overrideState = null) { }

	public override int get_value() { }

	public override void set_value(int value) { }

}

