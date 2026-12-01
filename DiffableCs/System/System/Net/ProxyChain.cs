namespace System.Net;

internal abstract class ProxyChain : IEquatable<T>, T, IEquatable<T>
{
	private class ThreadContext
	{
		internal int m_NestedIOCount; //Field offset: 0x10

		public ThreadContext() { }

	}

	private List<Uri> m_Cache; //Field offset: 0x10
	private bool m_CacheComplete; //Field offset: 0x18
	private ProxyEnumerator m_MainEnumerator; //Field offset: 0x20
	private Uri m_Destination; //Field offset: 0x28
	private HttpAbortDelegate m_HttpAbortDelegate; //Field offset: 0x30

	internal Uri Destination
	{
		 get { } //Length: 8
	}

	internal IEnumerator<Uri> Enumerator
	{
		 get { } //Length: 20
	}

	internal HttpAbortDelegate HttpAbortDelegate
	{
		 get { } //Length: 144
	}

	protected ProxyChain(Uri destination) { }

	internal virtual void Abort() { }

	public virtual void Dispose() { }

	internal Uri get_Destination() { }

	internal IEnumerator<Uri> get_Enumerator() { }

	internal HttpAbortDelegate get_HttpAbortDelegate() { }

	public IEnumerator<Uri> GetEnumerator() { }

	protected abstract bool GetNextProxy(out Uri proxy) { }

	internal bool HttpAbort(HttpWebRequest request, WebException webException) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

