namespace System.ComponentModel;

public class NestedContainer : Container, T2, T, T2
{
	private class CharDescriptor
	{
		public int MaskPosition; //Field offset: 0x10
		public CaseConversion CaseConversion; //Field offset: 0x14
		public CharType CharType; //Field offset: 0x18
		public bool IsAssigned; //Field offset: 0x1C

		public CharDescriptor(int maskPos, CharType charType) { }

		public override string ToString() { }

	}

	[CompilerGenerated]
	private readonly IComponent <Owner>k__BackingField; //Field offset: 0x40

	public IComponent Owner
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected virtual string OwnerName
	{
		 get { } //Length: 612
	}

	public NestedContainer(IComponent owner) { }

	protected override ISite CreateSite(IComponent component, string name) { }

	protected override void Dispose(bool disposing) { }

	[CompilerGenerated]
	public IComponent get_Owner() { }

	protected virtual string get_OwnerName() { }

	protected override object GetService(Type service) { }

	private void OnOwnerDisposed(object sender, EventArgs e) { }

}

