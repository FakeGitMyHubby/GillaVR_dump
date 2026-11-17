namespace Fusion;

[AttributeUsage(1)]
[Conditional("UNITY_WEBGL")]
[Preserve]
public class MarkPlatformAsWebIfUnityWebGlDefinedAttribute : Attribute
{

	public MarkPlatformAsWebIfUnityWebGlDefinedAttribute() { }

}

