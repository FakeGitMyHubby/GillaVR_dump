namespace UnityEngine.Experimental.Rendering;

internal class XRLayoutStack : IEquatable<T>
{
	private readonly Stack<XRLayout> m_Stack; //Field offset: 0x10

	public bool hasLayout
	{
		 get { } //Length: 80
	}

	public XRLayout top
	{
		 get { } //Length: 80
	}

	public XRLayoutStack() { }

	public void Dispose() { }

	public bool get_hasLayout() { }

	public XRLayout get_top() { }

	public XRLayout New() { }

	public void Release() { }

}

