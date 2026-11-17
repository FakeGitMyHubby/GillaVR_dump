namespace System.Runtime.Serialization;

internal class HybridObjectCache
{
	private Dictionary<string, object> objectDictionary; //Field offset: 0x10
	private Dictionary<string, object> referencedObjectDictionary; //Field offset: 0x18

	internal HybridObjectCache() { }

	internal void Add(string id, object obj) { }

	internal object GetObject(string id) { }

	internal bool IsObjectReferenced(string id) { }

	internal void Remove(string id) { }

}

