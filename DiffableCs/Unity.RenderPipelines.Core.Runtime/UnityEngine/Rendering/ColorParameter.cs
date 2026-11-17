namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class ColorParameter
{
	public bool hdr; //Field offset: 0x24
	public bool showAlpha; //Field offset: 0x25
	public bool showEyeDropper; //Field offset: 0x26

	public ColorParameter(Color value, bool overrideState = null) { }

	public ColorParameter(Color value, bool hdr, bool showAlpha, bool showEyeDropper, bool overrideState = null) { }

	public override void Interp(Color from, Color to, float t) { }

}

