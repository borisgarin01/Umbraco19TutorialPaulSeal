namespace Umbraco19TutorialPaulSeal.Models.ElementTypes.Settings;

[PublishedModel("chefSTipSettings")]
public sealed class ChefsTipSettings : PublishedElementModel
{
    public ChefsTipSettings(IPublishedElement content, IPublishedValueFallback publishedValueFallback) : base(content, publishedValueFallback)
    {
    }

    public bool Highlighted => this.Value<bool>("highlighted");
}
