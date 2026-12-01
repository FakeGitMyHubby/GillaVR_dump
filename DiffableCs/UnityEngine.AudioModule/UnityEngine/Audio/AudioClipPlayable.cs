namespace UnityEngine.Audio;

public struct AudioClipPlayable : PlayFabRequestEvent<ListDataConnectionsRequest>
{
	private PlayableHandle m_Handle; //Field offset: 0x0

	public bool Equals(AudioClipPlayable other) { }

	public PlayableHandle GetHandle() { }

}

