namespace UnityEngine;

internal struct AnimationEventBlittable : T
{
	private static GCHandlePool s_handlePool; //Field offset: 0x80000000
	internal float m_Time; //Field offset: 0x0
	internal nint m_FunctionName; //Field offset: 0x8
	internal nint m_StringParameter; //Field offset: 0x10
	internal nint m_ObjectReferenceParameter; //Field offset: 0x18
	internal float m_FloatParameter; //Field offset: 0x20
	internal int m_IntParameter; //Field offset: 0x24
	internal int m_MessageOptions; //Field offset: 0x28
	internal AnimationEventSource m_Source; //Field offset: 0x2C
	internal nint m_StateSender; //Field offset: 0x30
	internal AnimatorStateInfo m_AnimatorStateInfo; //Field offset: 0x38
	internal AnimatorClipInfo m_AnimatorClipInfo; //Field offset: 0x60

	public void Dispose() { }

	internal static void DisposeEvents(nint animationEventBlittableArray, int size) { }

	private static void FreeEventsInternal(nint value) { }

	internal static AnimationEvent PointerToAnimationEvent(nint animationEventBlittable) { }

	internal static AnimationEvent[] PointerToAnimationEvents(nint animationEventBlittableArray, int size) { }

	internal static AnimationEvent ToAnimationEvent(AnimationEventBlittable animationEventBlittable) { }

}

