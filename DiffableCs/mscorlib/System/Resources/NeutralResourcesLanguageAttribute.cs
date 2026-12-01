namespace System.Resources;

public sealed class NeutralResourcesLanguageAttribute : Attribute
{
	private readonly string <CultureName>k__BackingField; //Field offset: 0x10
	private readonly UltimateResourceFallbackLocation <Location>k__BackingField; //Field offset: 0x18

	public string CultureName
	{
		 get { } //Length: 8
	}

	public UltimateResourceFallbackLocation Location
	{
		 get { } //Length: 8
	}

	public NeutralResourcesLanguageAttribute(string cultureName) { }

	public string get_CultureName() { }

	public UltimateResourceFallbackLocation get_Location() { }

}

