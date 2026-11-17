namespace UnityEngine.UIElements;

internal static class WorldSpaceDataStore
{
	private static Dictionary<uint, WorldSpaceData> m_WorldSpaceData; //Field offset: 0x0

	private static WorldSpaceDataStore() { }

	public static void ClearLocalBounds3DData(VisualElement ve) { }

	public static void ClearWorldSpaceData(VisualElement ve) { }

	public static WorldSpaceData GetWorldSpaceData(VisualElement ve) { }

	public static void SetWorldSpaceData(VisualElement ve, WorldSpaceData data) { }

}

