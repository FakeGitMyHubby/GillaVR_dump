namespace System.Net.Mime;

internal class WriteStateInfoBase
{
	protected readonly byte[] _header; //Field offset: 0x10
	protected readonly byte[] _footer; //Field offset: 0x18
	protected readonly int _maxLineLength; //Field offset: 0x20
	protected byte[] _buffer; //Field offset: 0x28
	protected int _currentLineLength; //Field offset: 0x30
	protected int _currentBufferUsed; //Field offset: 0x34

	internal byte[] Buffer
	{
		 get { } //Length: 8
	}

	internal int CurrentLineLength
	{
		 get { } //Length: 8
	}

	internal byte[] Footer
	{
		 get { } //Length: 8
	}

	internal int FooterLength
	{
		 get { } //Length: 24
	}

	internal byte[] Header
	{
		 get { } //Length: 8
	}

	internal int Length
	{
		 get { } //Length: 8
	}

	internal int MaxLineLength
	{
		 get { } //Length: 8
	}

	internal WriteStateInfoBase() { }

	internal void Append(byte aByte) { }

	internal void Append(byte[] bytes) { }

	internal void AppendCRLF(bool includeSpace) { }

	internal void AppendFooter() { }

	internal void AppendHeader() { }

	private void EnsureSpaceInBuffer(int moreBytes) { }

	internal byte[] get_Buffer() { }

	internal int get_CurrentLineLength() { }

	internal byte[] get_Footer() { }

	internal int get_FooterLength() { }

	internal byte[] get_Header() { }

	internal int get_Length() { }

	internal int get_MaxLineLength() { }

	internal void Reset() { }

}

