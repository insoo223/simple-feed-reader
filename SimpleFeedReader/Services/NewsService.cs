
namespace SimpleFeedReader.Services;
public class NewsService
{
    private readonly IMapper _mapper;

    public NewsService(IMapper mapper)
    {
        _mapper = mapper;
    }

    public async Task<List<NewsStoryViewModel>> GetNews(string feedUrl)
    {
        var news = new List<NewsStoryViewModel>();
        var feedUri = new Uri(feedUrl);
        //Insoo modified after refering Copilot (Tue. Dec 09, 2025)
        var settings = new XmlReaderSettings
        {
            Async = true,
            DtdProcessing = DtdProcessing.Ignore, // or Parse if trusted
            XmlResolver = null // prevents XXE attacks
        };

        using (var xmlReader = XmlReader.Create(feedUri.ToString(), settings))
        {
            try
            {
                var feedReader = new RssFeedReader(xmlReader);

                while (await feedReader.Read())
                {
                    switch (feedReader.ElementType)
                    {
                        case SyndicationElementType.Item:
                            ISyndicationItem item = await feedReader.ReadItem();
                            var newsStory = _mapper.Map<NewsStoryViewModel>(item);
                            news.Add(newsStory);
                            break;

                        default:
                            break;
                    }
                }
            }
            catch (AggregateException ae)
            {
                throw ae.Flatten();
            }
        }
        //(End) Insoo modified after refering Copilot (Tue. Dec 09, 2025)
        /* Insoo commented out after refering Copilot (Tue. Dec 09, 2025)
        using (var xmlReader = XmlReader.Create(feedUri.ToString(),
               new XmlReaderSettings { Async = true }))
        {
            try
            {
                var feedReader = new RssFeedReader(xmlReader);

                while (await feedReader.Read())
                {
                    switch (feedReader.ElementType)
                    {
                        // RSS Item
                        case SyndicationElementType.Item:
                            ISyndicationItem item = await feedReader.ReadItem();
                            var newsStory = _mapper.Map<NewsStoryViewModel>(item);
                            news.Add(newsStory);
                            break;

                        // Something else
                        default:
                            break;
                    }
                }
            }
            catch (AggregateException ae)
            {
                throw ae.Flatten();
            }
        }
        */

        //(To see hot change effect)
        //Insoo modified after refering Copilot (Tue. Dec 09, 2025)
        return news.OrderByDescending(story => story.Published).ToList();
        //return news.OrderBy(story => story.Title).ToList(); 
        //return news.OrderBy(story => story.Published).ToList();
        //return news.OrderBy(story => story.Uri).ToList();
        //(End) (To see hot change effect)
    }
}

public class NewsStoryProfile : Profile
{
    public NewsStoryProfile()
    {
        // Create the AutoMapper mapping profile between the 2 objects.
        // ISyndicationItem.Id maps to NewsStoryViewModel.Uri.
        CreateMap<ISyndicationItem, NewsStoryViewModel>()
            .ForMember(dest => dest.Uri, opts => opts.MapFrom(src => src.Id));
    }
}
