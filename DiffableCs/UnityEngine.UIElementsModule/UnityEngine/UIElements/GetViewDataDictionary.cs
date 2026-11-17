namespace UnityEngine.UIElements;

internal delegate GetViewDataDictionary
{

	public GetViewDataDictionary(object object, nint method) { }

	public virtual ISerializableJsonDictionary Invoke() { }

}

