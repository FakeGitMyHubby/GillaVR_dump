namespace Newtonsoft.Json.Serialization;

public interface IValueProvider
{

	public object GetValue(object target) { }

	public void SetValue(object target, object value) { }

}

