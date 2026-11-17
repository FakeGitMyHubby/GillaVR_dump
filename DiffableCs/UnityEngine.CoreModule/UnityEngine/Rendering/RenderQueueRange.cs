namespace UnityEngine.Rendering;

public struct RenderQueueRange : AlignOfHelper<UnsafeList<PassData>>
{
	public static readonly int minimumBound; //Field offset: 0x0
	public static readonly int maximumBound; //Field offset: 0x4
	private int m_LowerBound; //Field offset: 0x0
	private int m_UpperBound; //Field offset: 0x4

	public static RenderQueueRange all
	{
		 get { } //Length: 8
	}

	public int lowerBound
	{
		 get { } //Length: 8
	}

	public static RenderQueueRange opaque
	{
		 get { } //Length: 8
	}

	public static RenderQueueRange transparent
	{
		 get { } //Length: 12
	}

	public int upperBound
	{
		 get { } //Length: 8
	}

	private static RenderQueueRange() { }

	public bool Equals(RenderQueueRange other) { }

	public override bool Equals(object obj) { }

	public static RenderQueueRange get_all() { }

	public int get_lowerBound() { }

	public static RenderQueueRange get_opaque() { }

	public static RenderQueueRange get_transparent() { }

	public int get_upperBound() { }

	public override int GetHashCode() { }

	public static bool op_Equality(RenderQueueRange left, RenderQueueRange right) { }

}

