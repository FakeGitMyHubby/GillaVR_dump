namespace UnityEngine.ProBuilder;

public sealed class WingedEdgeEnumerator : List<SerializationErrorCallback>, T, List<SetIntersectionRule>
{
	private WingedEdge m_Start; //Field offset: 0x10
	private WingedEdge m_Current; //Field offset: 0x18

	public WingedEdge Current
	{
		 get { } //Length: 8
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 8
	}

	public WingedEdgeEnumerator(WingedEdge start) { }

	public void Dispose() { }

	public WingedEdge get_Current() { }

	public bool MoveNext() { }

	public void Reset() { }

	private object System.Collections.IEnumerator.get_Current() { }

}

