namespace UnityEngine.UIElements;

public delegate DynamicAtlasCustomFilter
{

	public DynamicAtlasCustomFilter(object object, nint method) { }

	public virtual bool Invoke(Texture2D texture, ref DynamicAtlasFilters filtersToApply) { }

}

