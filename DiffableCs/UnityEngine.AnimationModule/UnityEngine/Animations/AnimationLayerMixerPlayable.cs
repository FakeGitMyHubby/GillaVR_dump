namespace UnityEngine.Animations;

public struct AnimationLayerMixerPlayable : T
{
	private static readonly AnimationLayerMixerPlayable m_NullPlayable; //Field offset: 0x0
	private PlayableHandle m_Handle; //Field offset: 0x0

	private static AnimationLayerMixerPlayable() { }

	internal AnimationLayerMixerPlayable(PlayableHandle handle, bool singleLayerOptimization = null) { }

	public bool Equals(AnimationLayerMixerPlayable other) { }

	public PlayableHandle GetHandle() { }

	private static void SetSingleLayerOptimizationInternal(ref PlayableHandle handle, bool value) { }

}

