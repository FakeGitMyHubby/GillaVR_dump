namespace UnityEngine.Playables;

public struct PlayableHandle : KVPair<EntityId, int>
{
	private static readonly PlayableHandle m_Null; //Field offset: 0x0
	internal nint m_Handle; //Field offset: 0x0
	internal uint m_Version; //Field offset: 0x8

	public static PlayableHandle Null
	{
		 get { } //Length: 72
	}

	internal static bool CompareVersion(PlayableHandle lhs, PlayableHandle rhs) { }

	public override bool Equals(object p) { }

	public bool Equals(PlayableHandle other) { }

	public static PlayableHandle get_Null() { }

	public override int GetHashCode() { }

	internal Type GetPlayableType() { }

	internal bool IsPlayableOfType() { }

	internal bool IsValid() { }

	public static bool op_Equality(PlayableHandle x, PlayableHandle y) { }

}

