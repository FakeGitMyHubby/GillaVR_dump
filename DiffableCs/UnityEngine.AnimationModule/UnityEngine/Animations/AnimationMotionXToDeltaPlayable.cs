namespace UnityEngine.Animations;

[NativeHeader("Modules/Animation/ScriptBindings/AnimationMotionXToDeltaPlayable.bindings.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimationMotionXToDeltaPlayableBindings", 2)]
internal struct AnimationMotionXToDeltaPlayable : IEquatable<K>
{
	private static readonly AnimationMotionXToDeltaPlayable m_NullPlayable; //Field offset: 0x0
	private PlayableHandle m_Handle; //Field offset: 0x0

	private static AnimationMotionXToDeltaPlayable() { }

	private AnimationMotionXToDeltaPlayable(PlayableHandle handle) { }

	public bool Equals(AnimationMotionXToDeltaPlayable other) { }

	public PlayableHandle GetHandle() { }

}

