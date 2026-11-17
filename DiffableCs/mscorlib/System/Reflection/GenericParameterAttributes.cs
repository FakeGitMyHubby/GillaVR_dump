namespace System.Reflection;

[Flags]
public enum GenericParameterAttributes : int
{
	None = null,
	VarianceMask = null,
	Covariant = null,
	Contravariant = null,
	SpecialConstraintMask = null,
	ReferenceTypeConstraint = null,
	NotNullableValueTypeConstraint = null,
	DefaultConstructorConstraint = null,
}

