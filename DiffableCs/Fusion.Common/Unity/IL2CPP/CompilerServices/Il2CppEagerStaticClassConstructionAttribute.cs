namespace Unity.IL2CPP.CompilerServices;

[AttributeUsage(12, Inherited = False, AllowMultiple = False)]
[Conditional("FUSION_UNITY")]
public class Il2CppEagerStaticClassConstructionAttribute : Attribute
{

	public Il2CppEagerStaticClassConstructionAttribute() { }

}

