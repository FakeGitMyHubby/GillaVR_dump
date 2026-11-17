namespace UnityEngine.Animations;

[NativeHeader("Modules/Animation/ScriptBindings/AnimationLayerMixerPlayable.bindings.h")]
[NativeHeader("Modules/Animation/Director/AnimationLayerMixerPlayable.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimationLayerMixerPlayableBindings", 2)]
public struct AnimationLayerMixerPlayable : IEquatable<K>
{
	private static readonly AnimationLayerMixerPlayable m_NullPlayable; //Field offset: 0x0
	private PlayableHandle m_Handle; //Field offset: 0x0

	private static AnimationLayerMixerPlayable() { }

	internal AnimationLayerMixerPlayable(PlayableHandle handle, bool singleLayerOptimization = null) { }

	public bool Equals(AnimationLayerMixerPlayable other) { }

	public PlayableHandle GetHandle() { }

	[NativeMethod(ThrowsException = True)]
	private static void SetSingleLayerOptimizationInternal(ref PlayableHandle handle, bool value) { }

}

