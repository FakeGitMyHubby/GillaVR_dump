namespace UnityEngine.Playables;

[RequiredByNativeCode]
public struct PlayableOutput : AlignOfHelper<UnsafeList<EntityId>>
{
	private static readonly PlayableOutput m_NullPlayableOutput; //Field offset: 0x0
	private PlayableOutputHandle m_Handle; //Field offset: 0x0

	private static PlayableOutput() { }

	[VisibleToOtherModules]
	internal PlayableOutput(PlayableOutputHandle handle) { }

	public bool Equals(PlayableOutput other) { }

	public PlayableOutputHandle GetHandle() { }

}

