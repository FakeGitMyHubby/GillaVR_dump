namespace UnityEngine.UIElements;

public struct AuthoringIdPath : T
{
	[SerializeField]
	private int[] m_PathIds; //Field offset: 0x0

	public ReadOnlySpan<int> path
	{
		 get { } //Length: 152
	}

	public AuthoringIdPath() { }

	private static int AggregateHashCode(ReadOnlySpan<int> path) { }

	public bool Equals(AuthoringIdPath other) { }

	public ReadOnlySpan<int> get_path() { }

	public override int GetHashCode() { }

	public override string ToString() { }

}

