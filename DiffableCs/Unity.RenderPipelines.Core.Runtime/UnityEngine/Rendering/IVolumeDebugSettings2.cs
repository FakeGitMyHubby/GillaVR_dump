namespace UnityEngine.Rendering;

public interface IVolumeDebugSettings2 : T
{

	public Type targetRenderPipeline
	{
		 get { } //Length: 0
	}

	public List<ValueTuple<string, Type>> volumeComponentsPathAndType
	{
		 get { } //Length: 0
	}

	public Type get_targetRenderPipeline() { }

	public List<ValueTuple<string, Type>> get_volumeComponentsPathAndType() { }

}

