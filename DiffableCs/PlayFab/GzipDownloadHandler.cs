//Type is in global namespace

public class GzipDownloadHandler : DownloadHandlerScript
{
	private byte[] _data; //Field offset: 0x18

	public byte[] Data
	{
		 get { } //Length: 8
	}

	public GzipDownloadHandler() { }

	protected override void CompleteContent() { }

	public byte[] get_Data() { }

	protected override byte[] GetData() { }

	protected override bool ReceiveData(byte[] data, int dataLength) { }

}

