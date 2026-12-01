namespace UnityEngine;

public class WaitForSecondsRealtime : CustomYieldInstruction
{
	private float <waitTime>k__BackingField; //Field offset: 0x10
	private float m_WaitUntilTime; //Field offset: 0x14

	public override bool keepWaiting
	{
		 get { } //Length: 156
	}

	public float waitTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public WaitForSecondsRealtime(float time) { }

	public override bool get_keepWaiting() { }

	public float get_waitTime() { }

	public override void Reset() { }

	public void set_waitTime(float value) { }

}

