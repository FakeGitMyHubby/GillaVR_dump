namespace Fusion;

public interface ISceneLoadStart : Action<IncrementStatisticVersionResponse>
{

	public void SceneLoadStart(SceneRef sceneRef) { }

}

