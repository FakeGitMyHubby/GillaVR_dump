namespace UnityEngine.UIElements;

public abstract class UxmlSerializedData
{
	private enum Flags : int
	{
		None = null,
		HasAuthoringId = null,
	}

	private static UxmlAttributeFlags s_CurrentDeserializeFlags; //Field offset: 0x0
	internal int uxmlAssetId; //Field offset: 0x10

	private static UxmlSerializedData() { }

	protected UxmlSerializedData() { }

	public abstract object CreateInstance() { }

	public abstract void Deserialize(object obj) { }

}

