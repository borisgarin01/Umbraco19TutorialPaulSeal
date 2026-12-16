namespace Umbraco19TutorialPaulSeal.Models;

[PublishedModel("ingredient")]
public class Ingredient : PublishedElementModel
{
    public Ingredient(IPublishedElement content, IPublishedValueFallback publishedValueFallback) : base(content, publishedValueFallback)
    {
    }

    public string Quantity => this.Value<string>("quantity");
    public string Item => this.Value<string>("item");
}
