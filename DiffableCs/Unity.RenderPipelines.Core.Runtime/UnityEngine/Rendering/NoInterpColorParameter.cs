namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class NoInterpColorParameter
{
	public bool hdr; //Field offset: 0x24
	public bool showAlpha; //Field offset: 0x25
	public bool showEyeDropper; //Field offset: 0x26

	public NoInterpColorParameter(Color value, bool overrideState = null) { }

	public NoInterpColorParameter(Color value, bool hdr, bool showAlpha, bool showEyeDropper, bool overrideState = null) { }

}

