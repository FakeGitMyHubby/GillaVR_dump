namespace UnityEngine.Animations;

[NativeHeader("Modules/Animation/ScriptBindings/AnimationClipPlayable.bindings.h")]
[NativeHeader("Modules/Animation/Director/AnimationClipPlayable.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimationClipPlayableBindings", 2)]
public struct AnimationClipPlayable : T
{
	private PlayableHandle m_Handle; //Field offset: 0x0

	public bool Equals(AnimationClipPlayable other) { }

	public PlayableHandle GetHandle() { }

}

