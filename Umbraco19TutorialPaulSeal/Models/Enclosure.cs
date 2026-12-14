namespace Umbraco19TutorialPaulSeal.Models;

[PublishedModel("enclosure")]
public sealed class Enclosure : PublishedContentModel
{
    public Enclosure(IPublishedContent content, IPublishedValueFallback publishedValueFallback) : base(content, publishedValueFallback)
    {
    }

    public bool UmbracoNaviHide => this.Value<bool>("umbracoNaviHide");
}
