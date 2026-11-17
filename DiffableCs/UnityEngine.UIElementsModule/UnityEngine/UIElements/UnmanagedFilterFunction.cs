namespace UnityEngine.UIElements;

[IsReadOnly]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
internal struct UnmanagedFilterFunction : T2
{
	private readonly FilterFunctionType m_Type; //Field offset: 0x0
	private readonly FixedBuffer4<FilterParameter> m_Parameters; //Field offset: 0x4
	private readonly int m_ParameterCount; //Field offset: 0x64
	private readonly EntityId m_CustomDefinition; //Field offset: 0x68

	private UnmanagedFilterFunction(FilterFunction filterFunction) { }

	public bool Equals(UnmanagedFilterFunction other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	public static bool op_Equality(UnmanagedFilterFunction lhs, UnmanagedFilterFunction rhs) { }

	public static UnmanagedFilterFunction op_Implicit(FilterFunction filterFunction) { }

	public static FilterFunction op_Implicit(UnmanagedFilterFunction unmanagedFilterFunction) { }

	private FilterFunction ToManaged() { }

}

