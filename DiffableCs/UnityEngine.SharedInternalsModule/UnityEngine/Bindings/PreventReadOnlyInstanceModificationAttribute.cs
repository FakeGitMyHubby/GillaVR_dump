namespace UnityEngine.Bindings;

[AttributeUsage(4, AllowMultiple = False, Inherited = False)]
[VisibleToOtherModules]
internal class PreventReadOnlyInstanceModificationAttribute : Attribute
{

	public PreventReadOnlyInstanceModificationAttribute() { }

}

