namespace Fusion;

public class EnableOnSingleRunner : Behaviour
{
	private static readonly List<Component> reusableComponentsList; //Field offset: 0x0
	private static readonly List<Component> reusableComponentsList2; //Field offset: 0x8
	public PreferredRunners PreferredRunner; //Field offset: 0x20
	public Component[] Components; //Field offset: 0x28
	private string _guid; //Field offset: 0x30

	private static EnableOnSingleRunner() { }

	public EnableOnSingleRunner() { }

	internal void AddNodes(List<RunnerVisibilityLink> existingNodes) { }

	public void FindNestedRecognizedTypes() { }

	private static Component[] FindRecognizedComponentsOnGameObject(GameObject go) { }

	private static Component[] FindRecognizedNestedComponents(GameObject go) { }

	public void FindRecognizedTypes() { }

}

