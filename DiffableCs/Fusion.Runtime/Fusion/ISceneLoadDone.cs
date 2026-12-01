namespace Fusion;

public interface ISceneLoadDone : IPropertyAccept<Scale>
{

	public void SceneLoadDone(in SceneLoadDoneArgs sceneInfo) { }

}

