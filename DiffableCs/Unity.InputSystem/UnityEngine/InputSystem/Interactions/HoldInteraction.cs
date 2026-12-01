namespace UnityEngine.InputSystem.Interactions;

public class HoldInteraction : T
{
	public float duration; //Field offset: 0x10
	public float pressPoint; //Field offset: 0x14
	private double m_TimePressed; //Field offset: 0x18

	private float durationOrDefault
	{
		 get { } //Length: 112
	}

	private float pressPointOrDefault
	{
		 get { } //Length: 88
	}

	public HoldInteraction() { }

	private float get_durationOrDefault() { }

	private float get_pressPointOrDefault() { }

	public void Process(ref InputInteractionContext context) { }

	public void Reset() { }

}

