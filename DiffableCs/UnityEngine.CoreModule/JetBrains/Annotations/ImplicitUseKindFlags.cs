namespace JetBrains.Annotations;

[Flags]
public enum ImplicitUseKindFlags : int
{
	Default = null,
	Access = null,
	Assign = null,
	InstantiatedWithFixedConstructorSignature = null,
	InstantiatedNoFixedConstructorSignature = null,
}

