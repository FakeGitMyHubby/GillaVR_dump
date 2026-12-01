namespace System.Security.Policy;

public sealed class Evidence : IConstructor<TextAutoSize>, T
{
	internal class StreamTokenReader : IConstructor<StylePropertyName>
	{
		internal StreamReader _in; //Field offset: 0x10
		internal int _numCharRead; //Field offset: 0x18

		internal int NumCharEncountered
		{
			 get { } //Length: 8
		}

		internal StreamTokenReader(StreamReader input) { }

		internal int get_NumCharEncountered() { }

		public virtual int Read() { }

	}

	private bool _locked; //Field offset: 0x10
	private ArrayList hostEvidenceList; //Field offset: 0x18
	private ArrayList assemblyEvidenceList; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 92
	}

	public bool IsSynchronized
	{
		 get { } //Length: 8
	}

	public object SyncRoot
	{
		 get { } //Length: 4
	}

	public Evidence() { }

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	public bool get_IsSynchronized() { }

	public object get_SyncRoot() { }

	public IEnumerator GetEnumerator() { }

}

