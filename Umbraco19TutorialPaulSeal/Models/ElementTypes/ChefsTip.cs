namespace Umbraco19TutorialPaulSeal.Models.ElementTypes;

[PublishedModel("chefsTip")]
public sealed class ChefsTip : PublishedElementModel
{
    public ChefsTip(IPublishedElement content, IPublishedValueFallback publishedValueFallback) : base(content, publishedValueFallback)
    {
    }

    public string Tip => this.Value<string>("tip");
}
