namespace Photon.Voice;

public class AudioInChangeNotifierNotSupported : T, IEnumerator<KeyValuePair<TKey, TValue>>
{

	public string Error
	{
		 get { } //Length: 64
	}

	public bool IsSupported
	{
		 get { } //Length: 8
	}

	public AudioInChangeNotifierNotSupported(Action callback, ILogger logger) { }

	public void Dispose() { }

	public string get_Error() { }

	public bool get_IsSupported() { }

}

