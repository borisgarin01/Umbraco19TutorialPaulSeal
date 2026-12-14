namespace Umbraco19TutorialPaulSeal.Models;

[PublishedModel("superhero")]
public class Superhero : PublishedContentModel
{
    public Superhero(IPublishedContent content, IPublishedValueFallback publishedValueFallback) : base(content, publishedValueFallback)
    {
    }

    public string Superpower => this.Value<string>("superpower");
    public string Weakness => this.Value<string>("weakness");
    public string OriginStory => this.Value<string>("originStory");
    public bool IsAVillain => this.Value<bool>("isAVillain");
    public string Catchphrase => this.Value<string>("catchphrase");
    public bool HasWeakness => !string.IsNullOrWhiteSpace(Weakness);
}
