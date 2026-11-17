namespace SouthPointe.Serialization.MessagePack;

public class FormatException : FormatException
{

	public FormatException() { }

	public FormatException(string message) { }

	public FormatException(ITypeHandler handler, Format format, FormatReader reader) { }

	public FormatException(Format format, FormatReader reader) { }

}

