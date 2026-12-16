namespace Umbraco19TutorialPaulSeal.Models;

[PublishedModel("recipe")]
public class Recipe : PublishedContentModel
{
    public Recipe(IPublishedContent content, IPublishedValueFallback publishedValueFallback) : base(content, publishedValueFallback)
    {
    }

    public BlockListModel Ingredients => this.Value<BlockListModel>("ingredients");
    public BlockListModel Method => this.Value<BlockListModel>("method");
}
