namespace Photon.Voice;

internal class DeviceEnumeratorNotSupported : DeviceEnumeratorBase
{
	private string message; //Field offset: 0x30

	public override string Error
	{
		 get { } //Length: 8
	}

	public override bool IsSupported
	{
		 get { } //Length: 8
	}

	public DeviceEnumeratorNotSupported(ILogger logger, string message) { }

	public override void Dispose() { }

	public override string get_Error() { }

	public override bool get_IsSupported() { }

	public override void Refresh() { }

}

