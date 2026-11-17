namespace Fusion;

[CreateAssetMenu(menuName = "Fusion/Menu/Menu Scene Info")]
public class FusionMenuSceneInfo : FusionScriptableObject
{
	public string Name; //Field offset: 0x18
	[ScenePath]
	public string ScenePath; //Field offset: 0x20
	public Sprite Preview; //Field offset: 0x28
	public bool IsHidden; //Field offset: 0x30

	public string NameOrSceneName
	{
		 get { } //Length: 48
	}

	public string SceneName
	{
		 get { } //Length: 112
	}

	public FusionMenuSceneInfo() { }

	public string get_NameOrSceneName() { }

	public string get_SceneName() { }

}

