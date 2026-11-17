namespace System.Resources;

internal sealed class RuntimeResourceSet : ResourceSet, T
{
	internal const int Version = null; //Field offset: 0x0
	private Dictionary<string, ResourceLocator> _resCache; //Field offset: 0x28
	private ResourceReader _defaultReader; //Field offset: 0x30
	private Dictionary<string, ResourceLocator> _caseInsensitiveTable; //Field offset: 0x38
	private bool _haveReadFromReader; //Field offset: 0x40

	internal RuntimeResourceSet(string fileName) { }

	internal RuntimeResourceSet(Stream stream) { }

	protected override void Dispose(bool disposing) { }

	public override IDictionaryEnumerator GetEnumerator() { }

	private IDictionaryEnumerator GetEnumeratorHelper() { }

	public override object GetObject(string key) { }

	public override object GetObject(string key, bool ignoreCase) { }

	private object GetObject(string key, bool ignoreCase, bool isString) { }

	public override string GetString(string key) { }

	public override string GetString(string key, bool ignoreCase) { }

	private object ResolveResourceLocator(ResourceLocator resLocation, string key, Dictionary<string, ResourceLocator> copyOfCache, bool keyInWrongCase) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

