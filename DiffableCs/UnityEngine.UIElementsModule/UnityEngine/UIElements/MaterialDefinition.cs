namespace UnityEngine.UIElements;

public struct MaterialDefinition : IEnumerator<U>
{
	private class MaterialProperty
	{
		private readonly string <Name>k__BackingField; //Field offset: 0x18
		private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 8
		}

		public MaterialProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override Material GetValue(ref MaterialDefinition container) { }

		public override void SetValue(ref MaterialDefinition container, Material value) { }

	}

	private Material m_Material; //Field offset: 0x0
	internal List<MaterialPropertyValue> propertyValues; //Field offset: 0x8

	public Material material
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal MaterialDefinition(Material m, List<MaterialPropertyValue> propertyValues) { }

	internal MaterialDefinition(MaterialDefinition other) { }

	public bool Equals(MaterialDefinition other) { }

	public override bool Equals(object obj) { }

	internal static MaterialDefinition From(UnmanagedMaterialDefinition unmanagedMaterialDefinition) { }

	public static MaterialDefinition FromMaterial(Material m) { }

	public Material get_material() { }

	public override int GetHashCode() { }

	public static bool op_Equality(MaterialDefinition lhs, MaterialDefinition rhs) { }

	public static MaterialDefinition op_Implicit(Material m) { }

	public static bool op_Inequality(MaterialDefinition lhs, MaterialDefinition rhs) { }

	public void set_material(Material value) { }

	public override string ToString() { }

}

