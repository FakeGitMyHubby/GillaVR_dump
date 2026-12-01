namespace System.Collections;

public class CaseInsensitiveHashCodeProvider : IEnumerable<T>
{
	private readonly CompareInfo _compareInfo; //Field offset: 0x10

	public CaseInsensitiveHashCodeProvider() { }

	public CaseInsensitiveHashCodeProvider(CultureInfo culture) { }

	public int GetHashCode(object obj) { }

}

