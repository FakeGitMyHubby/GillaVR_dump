namespace Oculus.Platform.Models;

public class ContentRating
{
	private string <AgeRatingImageUri>k__BackingField; //Field offset: 0x10
	private string <AgeRatingText>k__BackingField; //Field offset: 0x18
	public readonly string[] Descriptors; //Field offset: 0x20
	public readonly string[] InteractiveElements; //Field offset: 0x28
	private string <RatingDefinitionUri>k__BackingField; //Field offset: 0x30

	public string AgeRatingImageUri
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string AgeRatingText
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string RatingDefinitionUri
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ContentRating() { }

	public string get_AgeRatingImageUri() { }

	public string get_AgeRatingText() { }

	public string get_RatingDefinitionUri() { }

	public void set_AgeRatingImageUri(string value) { }

	public void set_AgeRatingText(string value) { }

	public void set_RatingDefinitionUri(string value) { }

	public string ToJson() { }

}

