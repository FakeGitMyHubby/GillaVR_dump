namespace UnityEngine.Rendering.LookDev;

[Obsolete("IDataProvider is deprecated", False)]
public interface IDataProvider
{

	public IEnumerable<string> supportedDebugModes
	{
		 get { } //Length: 0
	}

	public void Cleanup(StageRuntimeInterface SRI) { }

	public void FirstInitScene(StageRuntimeInterface stage) { }

	public IEnumerable<string> get_supportedDebugModes() { }

	public void GetShadowMask(ref RenderTexture output, StageRuntimeInterface stage) { }

	public void OnBeginRendering(StageRuntimeInterface stage) { }

	public void OnEndRendering(StageRuntimeInterface stage) { }

	public void UpdateDebugMode(int debugIndex) { }

	public void UpdateSky(Camera camera, Sky sky, StageRuntimeInterface stage) { }

}

