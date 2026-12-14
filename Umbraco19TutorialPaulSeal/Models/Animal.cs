namespace Umbraco19TutorialPaulSeal.Models;

[PublishedModel("animal")]
public class Animal : PublishedContentModel
{
    public Animal(IPublishedContent content, IPublishedValueFallback publishedValueFallback) : base(content, publishedValueFallback)
    {
    }

    public string Species => this.Value<string>("species");
    public string FunFact => this.Value<string>("funFact");
    public string FavouriteSnack => this.Value<string>("favouriteSnack");
    public bool CurrentlyAsleep => this.Value<bool>("currentlyAsleep");
}
