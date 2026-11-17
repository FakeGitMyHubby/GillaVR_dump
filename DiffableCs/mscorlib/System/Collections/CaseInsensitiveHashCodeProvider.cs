namespace System.Collections;

[Obsolete("Please use StringComparer instead.")]
public class CaseInsensitiveHashCodeProvider : TSource
{
	private readonly CompareInfo _compareInfo; //Field offset: 0x10

	public CaseInsensitiveHashCodeProvider() { }

	public CaseInsensitiveHashCodeProvider(CultureInfo culture) { }

	public int GetHashCode(object obj) { }

}

