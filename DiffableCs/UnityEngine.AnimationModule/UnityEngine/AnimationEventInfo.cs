namespace UnityEngine;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[RequiredByNativeCode]
public struct AnimationEventInfo
{
	private nint m_EventPtr; //Field offset: 0x0
	private float m_Time; //Field offset: 0x8
	private float m_FloatParameter; //Field offset: 0xC
	private int m_IntParameter; //Field offset: 0x10
	private int m_MessageOptions; //Field offset: 0x14
	private AnimationEventSource m_Source; //Field offset: 0x18
	private AnimatorStateInfo m_AnimatorStateInfo; //Field offset: 0x1C
	private AnimatorClipInfo m_AnimatorClipInfo; //Field offset: 0x40

}

