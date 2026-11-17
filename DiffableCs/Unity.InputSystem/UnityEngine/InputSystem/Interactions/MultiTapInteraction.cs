namespace UnityEngine.InputSystem.Interactions;

public class MultiTapInteraction : T, Action<TValue>
{
	internal enum ButtonBits : int
	{
		Up = null,
		Down = null,
		Left = null,
		Right = null,
	}

	[Tooltip("The maximum time (in seconds) allowed to elapse between pressing and releasing a control for it to register as a tap.")]
	public float tapTime; //Field offset: 0x10
	[Tooltip("The maximum delay (in seconds) allowed between each tap. If this time is exceeded, the multi-tap is canceled.")]
	public float tapDelay; //Field offset: 0x14
	[Tooltip("How many taps need to be performed in succession. Two means double-tap, three means triple-tap, and so on.")]
	public int tapCount; //Field offset: 0x18
	public float pressPoint; //Field offset: 0x1C
	private TapPhase m_CurrentTapPhase; //Field offset: 0x20
	private int m_CurrentTapCount; //Field offset: 0x24
	private double m_CurrentTapStartTime; //Field offset: 0x28
	private double m_LastTapReleaseTime; //Field offset: 0x30

	private float pressPointOrDefault
	{
		 get { } //Length: 88
	}

	private float releasePointOrDefault
	{
		 get { } //Length: 128
	}

	internal float tapDelayOrDefault
	{
		 get { } //Length: 112
	}

	private float tapTimeOrDefault
	{
		 get { } //Length: 112
	}

	public MultiTapInteraction() { }

	private float get_pressPointOrDefault() { }

	private float get_releasePointOrDefault() { }

	internal float get_tapDelayOrDefault() { }

	private float get_tapTimeOrDefault() { }

	public void Process(ref InputInteractionContext context) { }

	public void Reset() { }

}

