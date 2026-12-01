namespace UnityEngine.InputSystem.Interactions;

public class PressInteraction : IList<CustomAttributeNamedArgument>
{
	public float pressPoint; //Field offset: 0x10
	public PressBehavior behavior; //Field offset: 0x14
	private bool m_WaitingForRelease; //Field offset: 0x18

	private float pressPointOrDefault
	{
		 get { } //Length: 88
	}

	private float releasePointOrDefault
	{
		 get { } //Length: 128
	}

	public PressInteraction() { }

	private float get_pressPointOrDefault() { }

	private float get_releasePointOrDefault() { }

	public void Process(ref InputInteractionContext context) { }

	public void Reset() { }

}

