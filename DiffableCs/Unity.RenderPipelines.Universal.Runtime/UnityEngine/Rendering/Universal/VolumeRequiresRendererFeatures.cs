namespace UnityEngine.Rendering.Universal;

public sealed class VolumeRequiresRendererFeatures : Attribute
{
	internal HashSet<Type> TargetFeatureTypes; //Field offset: 0x10

	public VolumeRequiresRendererFeatures(Type[] featureTypes) { }

}

