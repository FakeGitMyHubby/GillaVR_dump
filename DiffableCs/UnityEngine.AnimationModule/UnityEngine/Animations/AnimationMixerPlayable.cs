namespace UnityEngine.Animations;

[NativeHeader("Modules/Animation/Director/AnimationMixerPlayable.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationMixerPlayable.bindings.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimationMixerPlayableBindings", 2)]
public struct AnimationMixerPlayable : T
{
	private static readonly AnimationMixerPlayable m_NullPlayable; //Field offset: 0x0
	private PlayableHandle m_Handle; //Field offset: 0x0

	private static AnimationMixerPlayable() { }

	internal AnimationMixerPlayable(PlayableHandle handle) { }

	public bool Equals(AnimationMixerPlayable other) { }

	public PlayableHandle GetHandle() { }

}

