namespace System.Xml;

internal abstract class ArrayHelper`2
{

	protected ArrayHelper`2() { }

	public T[] ReadArray(XmlDictionaryReader reader, T localName, T namespaceUri, int maxArrayLength) { }

	protected abstract int ReadArray(XmlDictionaryReader reader, T localName, T namespaceUri, T[] array, int offset, int count) { }

	public void WriteArray(XmlDictionaryWriter writer, string prefix, T localName, T namespaceUri, XmlDictionaryReader reader) { }

	protected abstract void WriteArray(XmlDictionaryWriter writer, string prefix, T localName, T namespaceUri, T[] array, int offset, int count) { }

}

