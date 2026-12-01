namespace UnityEngine.UIElements;

internal struct UxmlNamespaceDefinition : IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>>
{
	private static readonly UxmlNamespaceDefinition <Empty>k__BackingField; //Field offset: 0x0
	public string prefix; //Field offset: 0x0
	public string resolvedNamespace; //Field offset: 0x8

	public static UxmlNamespaceDefinition Empty
	{
		 get { } //Length: 72
	}

	public bool Equals(UxmlNamespaceDefinition other) { }

	public override bool Equals(object obj) { }

	public static UxmlNamespaceDefinition get_Empty() { }

	public override int GetHashCode() { }

	public static bool op_Equality(UxmlNamespaceDefinition lhs, UxmlNamespaceDefinition rhs) { }

}

