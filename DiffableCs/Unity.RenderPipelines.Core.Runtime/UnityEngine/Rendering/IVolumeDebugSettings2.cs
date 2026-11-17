namespace UnityEngine.Rendering;

[Obsolete("This is not longer supported Please use DebugDisplaySettingsVolume. #from(6000.2)")]
public interface IVolumeDebugSettings2 : T8
{

	[Obsolete("This property is obsolete and kept only for not breaking user code. VolumeDebugSettings will use current pipeline when it needs to gather volume component types and paths. #from(2023.2)")]
	public Type targetRenderPipeline
	{
		 get { } //Length: 0
	}

	[Obsolete("This property is obsolete and kept only for not breaking user code. VolumeDebugSettings will use current pipeline when it needs to gather volume component types and paths. #from(2023.2)")]
	public List<ValueTuple<string, Type>> volumeComponentsPathAndType
	{
		 get { } //Length: 0
	}

	public Type get_targetRenderPipeline() { }

	public List<ValueTuple<string, Type>> get_volumeComponentsPathAndType() { }

}

