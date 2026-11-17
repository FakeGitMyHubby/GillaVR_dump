namespace Oculus.Platform.Models;

[Preserve]
public class ContentRating
{
	[CompilerGenerated]
	private string <AgeRatingImageUri>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <AgeRatingText>k__BackingField; //Field offset: 0x18
	[JsonProperty("descriptors")]
	[Preserve]
	public readonly string[] Descriptors; //Field offset: 0x20
	[JsonProperty("interactive_elements")]
	[Preserve]
	public readonly string[] InteractiveElements; //Field offset: 0x28
	[CompilerGenerated]
	private string <RatingDefinitionUri>k__BackingField; //Field offset: 0x30

	[JsonProperty("age_rating_image_uri")]
	[Preserve]
	public string AgeRatingImageUri
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("age_rating_text")]
	[Preserve]
	public string AgeRatingText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("rating_definition_uri")]
	[Preserve]
	public string RatingDefinitionUri
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ContentRating() { }

	[CompilerGenerated]
	public string get_AgeRatingImageUri() { }

	[CompilerGenerated]
	public string get_AgeRatingText() { }

	[CompilerGenerated]
	public string get_RatingDefinitionUri() { }

	[CompilerGenerated]
	public void set_AgeRatingImageUri(string value) { }

	[CompilerGenerated]
	public void set_AgeRatingText(string value) { }

	[CompilerGenerated]
	public void set_RatingDefinitionUri(string value) { }

	public string ToJson() { }

}

