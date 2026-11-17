namespace SouthPointe.Serialization.MessagePack;

public interface ITypeHandler
{

	public object Read(Format format, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

