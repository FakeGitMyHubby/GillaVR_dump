namespace System.Net;

public abstract class WebResponse : MarshalByRefObject, T, IEquatable<T>
{
	private bool m_IsCacheFresh; //Field offset: 0x18
	private bool m_IsFromCache; //Field offset: 0x19

	public virtual long ContentLength
	{
		 get { } //Length: 36
		 set { } //Length: 36
	}

	public virtual string ContentType
	{
		 get { } //Length: 36
		 set { } //Length: 36
	}

	public virtual WebHeaderCollection Headers
	{
		 get { } //Length: 36
	}

	internal bool InternalSetFromCache
	{
		 set { } //Length: 8
	}

	internal bool InternalSetIsCacheFresh
	{
		 set { } //Length: 8
	}

	internal virtual bool IsCacheFresh
	{
		 get { } //Length: 8
	}

	public virtual bool IsFromCache
	{
		 get { } //Length: 8
	}

	public virtual bool IsMutuallyAuthenticated
	{
		 get { } //Length: 8
	}

	public virtual Uri ResponseUri
	{
		 get { } //Length: 36
	}

	public virtual bool SupportsHeaders
	{
		 get { } //Length: 8
	}

	protected WebResponse() { }

	protected WebResponse(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public virtual void Close() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public virtual long get_ContentLength() { }

	public virtual string get_ContentType() { }

	public virtual WebHeaderCollection get_Headers() { }

	internal virtual bool get_IsCacheFresh() { }

	public virtual bool get_IsFromCache() { }

	public virtual bool get_IsMutuallyAuthenticated() { }

	public virtual Uri get_ResponseUri() { }

	public virtual bool get_SupportsHeaders() { }

	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public virtual Stream GetResponseStream() { }

	public virtual void set_ContentLength(long value) { }

	public virtual void set_ContentType(string value) { }

	internal void set_InternalSetFromCache(bool value) { }

	internal void set_InternalSetIsCacheFresh(bool value) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

