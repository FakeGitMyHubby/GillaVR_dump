namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class IntParameter
{

	public IntParameter(int value, bool overrideState = null) { }

	public sealed override void Interp(int from, int to, float t) { }

}

