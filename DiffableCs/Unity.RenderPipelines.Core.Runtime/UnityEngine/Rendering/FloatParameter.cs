namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class FloatParameter
{

	public FloatParameter(float value, bool overrideState = null) { }

	public sealed override void Interp(float from, float to, float t) { }

}

