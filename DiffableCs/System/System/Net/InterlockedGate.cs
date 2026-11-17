namespace System.Net;

internal struct InterlockedGate
{
	internal const int Open = null; //Field offset: 0x0
	internal const int Triggering = null; //Field offset: 0x0
	internal const int Triggered = null; //Field offset: 0x0
	internal const int Signaling = null; //Field offset: 0x0
	internal const int Signaled = null; //Field offset: 0x0
	internal const int Completed = null; //Field offset: 0x0
	private int m_State; //Field offset: 0x0

	internal bool Complete() { }

	internal void FinishSignaling() { }

	internal void FinishTriggering() { }

	internal void Reset() { }

	internal bool StartSignaling(bool exclusive) { }

	internal bool StartTriggering(bool exclusive) { }

	internal bool Trigger(bool exclusive) { }

}

