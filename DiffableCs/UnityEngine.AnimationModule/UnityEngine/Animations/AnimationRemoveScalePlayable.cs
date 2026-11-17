namespace UnityEngine.Animations;

[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationRemoveScalePlayable.bindings.h")]
[NativeHeader("Modules/Animation/Director/AnimationRemoveScalePlayable.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimationRemoveScalePlayableBindings", 2)]
internal struct AnimationRemoveScalePlayable : T
{
	private static readonly AnimationRemoveScalePlayable m_NullPlayable; //Field offset: 0x0
	private PlayableHandle m_Handle; //Field offset: 0x0

	private static AnimationRemoveScalePlayable() { }

	internal AnimationRemoveScalePlayable(PlayableHandle handle) { }

	public bool Equals(AnimationRemoveScalePlayable other) { }

	public PlayableHandle GetHandle() { }

}

