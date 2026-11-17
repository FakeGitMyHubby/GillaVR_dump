namespace UnityEngine.Rendering.Universal;

[Obsolete("This is not longer supported Please use DebugDisplaySettingsVolume. #from(6000.2)")]
public class UniversalRenderPipelineVolumeDebugSettings
{

	public override LayerMask selectedCameraLayerMask
	{
		 get { } //Length: 236
	}

	public override Vector3 selectedCameraPosition
	{
		 get { } //Length: 256
	}

	public override VolumeStack selectedCameraVolumeStack
	{
		 get { } //Length: 320
	}

	[Obsolete("This property is obsolete and kept only for not breaking user code. VolumeDebugSettings will use current pipeline when it needs to gather volume component types and paths. #from(2023.2)")]
	public override Type targetRenderPipeline
	{
		 get { } //Length: 96
	}

	public UniversalRenderPipelineVolumeDebugSettings() { }

	public override LayerMask get_selectedCameraLayerMask() { }

	public override Vector3 get_selectedCameraPosition() { }

	public override VolumeStack get_selectedCameraVolumeStack() { }

	public override Type get_targetRenderPipeline() { }

}

