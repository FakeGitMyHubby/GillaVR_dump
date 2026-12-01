namespace Fusion;

internal static class ReaderWriterCache
{
	private static readonly Dictionary<Type, object> _readerWriters; //Field offset: 0x0

	private static ReaderWriterCache() { }

	public static IElementReaderWriter<TSize> Get(Type readerWriterType) { }

}

