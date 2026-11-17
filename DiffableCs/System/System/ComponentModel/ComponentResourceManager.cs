namespace System.ComponentModel;

public class ComponentResourceManager : ResourceManager
{
	private Hashtable _resourceSets; //Field offset: 0x88
	private CultureInfo _neutralResourcesCulture; //Field offset: 0x90

	private CultureInfo NeutralResourcesCulture
	{
		 get { } //Length: 148
	}

	public ComponentResourceManager() { }

	public ComponentResourceManager(Type t) { }

	public void ApplyResources(object value, string objectName) { }

	public virtual void ApplyResources(object value, string objectName, CultureInfo culture) { }

	private SortedList<string, object> FillResources(CultureInfo culture, out ResourceSet resourceSet) { }

	private CultureInfo get_NeutralResourcesCulture() { }

}

