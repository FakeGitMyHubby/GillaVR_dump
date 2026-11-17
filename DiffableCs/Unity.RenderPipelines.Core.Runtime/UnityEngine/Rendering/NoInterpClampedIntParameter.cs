namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class NoInterpClampedIntParameter
{
	public int min; //Field offset: 0x18
	public int max; //Field offset: 0x1C

	public override int value
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public NoInterpClampedIntParameter(int value, int min, int max, bool overrideState = null) { }

	public override int get_value() { }

	public override void set_value(int value) { }

}

