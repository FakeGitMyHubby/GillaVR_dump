namespace UnityEngine.Animations;

[NativeHeader("Modules/Animation/ScriptBindings/AnimatorControllerPlayable.bindings.h")]
[NativeHeader("Modules/Animation/ScriptBindings/Animator.bindings.h")]
[NativeHeader("Modules/Animation/Director/AnimatorControllerPlayable.h")]
[NativeHeader("Modules/Animation/RuntimeAnimatorController.h")]
[NativeHeader("Modules/Animation/AnimatorInfo.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimatorControllerPlayableBindings", 2)]
public struct AnimatorControllerPlayable : T
{
	private static readonly AnimatorControllerPlayable m_NullPlayable; //Field offset: 0x0
	private PlayableHandle m_Handle; //Field offset: 0x0

	private static AnimatorControllerPlayable() { }

	internal AnimatorControllerPlayable(PlayableHandle handle) { }

	public bool Equals(AnimatorControllerPlayable other) { }

	public PlayableHandle GetHandle() { }

	public void SetHandle(PlayableHandle handle) { }

}

