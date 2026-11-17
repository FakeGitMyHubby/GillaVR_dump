namespace Fusion;

[AttributeUsage(128)]
[Conditional("FUSION_UNITY")]
[Conditional("UNITY_EDITOR")]
[Conditional("UNITY_2020_1_OR_NEWER")]
[UnityPropertyAttributeProxy(typeof(SerializeReference))]
public sealed class UnitySerializeReference : Attribute
{

	public UnitySerializeReference() { }

}

