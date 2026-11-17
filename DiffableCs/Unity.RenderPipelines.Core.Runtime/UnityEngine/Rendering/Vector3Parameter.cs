namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class Vector3Parameter
{

	public Vector3Parameter(Vector3 value, bool overrideState = null) { }

	public override void Interp(Vector3 from, Vector3 to, float t) { }

}

