namespace UnityEngine.VFX;

public class VisualEffect : Behaviour
{
	private VFXEventAttribute m_cachedEventAttribute; //Field offset: 0x18
	public Action<VFXOutputEventArgs> outputEventReceived; //Field offset: 0x20

	public VisualEffectAsset visualEffectAsset
	{
		 get { } //Length: 148
	}

	public VFXEventAttribute CreateVFXEventAttribute() { }

	public VisualEffectAsset get_visualEffectAsset() { }

	private static nint get_visualEffectAsset_Injected(nint _unity_self) { }

	private static VFXEventAttribute InvokeGetCachedEventAttributeForOutputEvent_Internal(VisualEffect source) { }

	private static void InvokeOutputEventReceived_Internal(VisualEffect source, int eventNameId) { }

}

