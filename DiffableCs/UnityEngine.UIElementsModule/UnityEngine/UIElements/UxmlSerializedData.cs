namespace UnityEngine.UIElements;

public abstract class UxmlSerializedData
{
	[Flags]
	private enum Flags : int
	{
		None = null,
		HasAuthoringId = null,
	}

	private static UxmlAttributeFlags s_CurrentDeserializeFlags; //Field offset: 0x0
	[HideInInspector]
	[SerializeField]
	[UxmlIgnore]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal int uxmlAssetId; //Field offset: 0x10

	private static UxmlSerializedData() { }

	protected UxmlSerializedData() { }

	public abstract object CreateInstance() { }

	public abstract void Deserialize(object obj) { }

}

