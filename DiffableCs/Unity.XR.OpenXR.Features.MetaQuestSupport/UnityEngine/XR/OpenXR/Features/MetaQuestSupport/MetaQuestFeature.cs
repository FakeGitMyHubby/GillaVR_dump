namespace UnityEngine.XR.OpenXR.Features.MetaQuestSupport;

public class MetaQuestFeature : OpenXRFeature, PlayFabRequestEvent<RolloverContainerRegistryCredentialsRequest>
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	public const string featureId = null; //Field offset: 0x0
	private const string ambientOcclusionScriptName = null; //Field offset: 0x0

	public MetaQuestFeature() { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

}

