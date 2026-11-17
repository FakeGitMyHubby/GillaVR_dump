namespace System.Xml;

internal delegate CachingEventHandler
{

	public CachingEventHandler(object object, nint method) { }

	public virtual void Invoke(XsdCachingReader cachingReader) { }

}

