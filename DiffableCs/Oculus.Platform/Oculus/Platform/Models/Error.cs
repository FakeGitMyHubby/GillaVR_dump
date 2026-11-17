namespace Oculus.Platform.Models;

public class Error
{
	private static readonly JsonSerializerSettings ErrorDeserializationSettings; //Field offset: 0x0
	public readonly int Code; //Field offset: 0x10
	public readonly int HttpCode; //Field offset: 0x14
	public readonly string Message; //Field offset: 0x18

	private static Error() { }

	public Error(int code, string message, int httpCode = null) { }

	public static Error FromStatus(HorizonStatus status) { }

}

