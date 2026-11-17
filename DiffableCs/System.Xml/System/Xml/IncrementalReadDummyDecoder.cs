namespace System.Xml;

internal class IncrementalReadDummyDecoder : IncrementalReadDecoder
{

	internal override int DecodedCount
	{
		 get { } //Length: 8
	}

	internal override bool IsFull
	{
		 get { } //Length: 8
	}

	public IncrementalReadDummyDecoder() { }

	internal override int Decode(char[] chars, int startPos, int len) { }

	internal override int Decode(string str, int startPos, int len) { }

	internal override int get_DecodedCount() { }

	internal override bool get_IsFull() { }

	internal override void Reset() { }

	internal override void SetNextOutputBuffer(Array array, int offset, int len) { }

}

