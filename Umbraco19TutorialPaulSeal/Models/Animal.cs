using System.IO;
using Umbraco.Cms.Core.PropertyEditors.ValueConverters;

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

    // "animalPhoto" is an Image Cropper property, not a Media Picker.
    private ImageCropperValue AnimalPhoto => this.Value<ImageCropperValue>("animalPhoto");

    public string Portrait => GetCropUrlFor("portrait");

    public string Square => GetCropUrlFor("square");

    public string Wide => GetCropUrlFor("wide");

    private string GetCropUrlFor(string cropAlias)
    {
        if (AnimalPhoto is null || !AnimalPhoto.HasImage())
        {
            return string.Empty;
        }

        return this.GetCropUrl("animalPhoto", cropAlias) ?? string.Empty;
    }

    public string AnimalPhotoAltText => this.Value<string>("animalPhotoAltText");
}
