namespace Umbraco19TutorialPaulSeal.Models;

[PublishedModel("methodStep")]
public class MethodStep : PublishedElementModel
{
    public MethodStep(IPublishedElement content, IPublishedValueFallback publishedValueFallback) : base(content, publishedValueFallback)
    {
    }
    public string Instruction => this.Value<string>("instruction");
}
