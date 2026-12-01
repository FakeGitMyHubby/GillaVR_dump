namespace UnityEngine.InputSystem.Interactions;

public class TapInteraction : IList<DelaunayTriangle>
{
	public float duration; //Field offset: 0x10
	public float pressPoint; //Field offset: 0x14
	private double m_TapStartTime; //Field offset: 0x18
	private bool canceledFromTimerExpired; //Field offset: 0x20

	private float durationOrDefault
	{
		 get { } //Length: 112
	}

	private float pressPointOrDefault
	{
		 get { } //Length: 88
	}

	private float releasePointOrDefault
	{
		 get { } //Length: 128
	}

	public TapInteraction() { }

	private float get_durationOrDefault() { }

	private float get_pressPointOrDefault() { }

	private float get_releasePointOrDefault() { }

	public void Process(ref InputInteractionContext context) { }

	public void Reset() { }

}

