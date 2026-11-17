namespace UnityEngine;

[NativeHeader("Modules/Animation/AnimatorInfo.h")]
[NativeHeader("Modules/Animation/ScriptBindings/Animation.bindings.h")]
[UsedByNativeCode]
public struct AnimatorClipInfo
{
	private EntityId m_ClipEntityId; //Field offset: 0x0
	private float m_Weight; //Field offset: 0x8

	public AnimationClip clip
	{
		 get { } //Length: 76
	}

	public float weight
	{
		 get { } //Length: 8
	}

	public AnimationClip get_clip() { }

	public float get_weight() { }

	[FreeFunction("AnimationBindings::InstanceIDToAnimationClipPPtr")]
	private static AnimationClip InstanceIDToAnimationClipPPtr(EntityId entityId) { }

	private static nint InstanceIDToAnimationClipPPtr_Injected(in EntityId entityId) { }

}

