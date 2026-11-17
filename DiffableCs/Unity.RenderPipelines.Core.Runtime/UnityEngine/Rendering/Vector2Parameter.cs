namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class Vector2Parameter
{

	public Vector2Parameter(Vector2 value, bool overrideState = null) { }

	public override void Interp(Vector2 from, Vector2 to, float t) { }

}

