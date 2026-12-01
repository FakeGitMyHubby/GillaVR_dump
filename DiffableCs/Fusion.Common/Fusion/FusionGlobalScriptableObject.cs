namespace Fusion;

public abstract class FusionGlobalScriptableObject : FusionScriptableObject
{
	private static class Cache
	{
		public static Dictionary<string, object> Types; //Field offset: 0x0

		private static Cache() { }

	}

	private class TypeFullNameComparer : ObjectPool<DocumentNode>
	{

		public TypeFullNameComparer() { }

		public bool Equals(Type x, Type y) { }

		public int GetHashCode(Type obj) { }

	}

	private static readonly Lazy<FusionGlobalScriptableObjectSourceAttribute[]> s_sourceAttributes; //Field offset: 0x0
	internal static readonly HashSet<Type> _typesFailedToLoad; //Field offset: 0x8

	internal static FusionGlobalScriptableObjectSourceAttribute[] SourceAttributes
	{
		 get { } //Length: 120
	}

	private static FusionGlobalScriptableObject() { }

	protected FusionGlobalScriptableObject() { }

	public static void ClearTypesFailedToLoad() { }

	internal static FusionGlobalScriptableObjectSourceAttribute[] get_SourceAttributes() { }

}

