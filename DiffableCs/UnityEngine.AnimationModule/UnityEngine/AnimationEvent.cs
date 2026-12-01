namespace UnityEngine;

public sealed class AnimationEvent
{
	internal float m_Time; //Field offset: 0x10
	internal string m_FunctionName; //Field offset: 0x18
	internal string m_StringParameter; //Field offset: 0x20
	internal Object m_ObjectReferenceParameter; //Field offset: 0x28
	internal float m_FloatParameter; //Field offset: 0x30
	internal int m_IntParameter; //Field offset: 0x34
	internal int m_MessageOptions; //Field offset: 0x38
	internal AnimationEventSource m_Source; //Field offset: 0x3C
	internal AnimationState m_StateSender; //Field offset: 0x40
	internal AnimatorStateInfo m_AnimatorStateInfo; //Field offset: 0x48
	internal AnimatorClipInfo m_AnimatorClipInfo; //Field offset: 0x70

	public AnimatorClipInfo animatorClipInfo
	{
		 get { } //Length: 128
	}

	public string functionName
	{
		 get { } //Length: 8
	}

	public bool isFiredByAnimator
	{
		 get { } //Length: 16
	}

	public float time
	{
		 get { } //Length: 8
	}

	public AnimationEvent() { }

	public AnimatorClipInfo get_animatorClipInfo() { }

	public string get_functionName() { }

	public bool get_isFiredByAnimator() { }

	public float get_time() { }

}

