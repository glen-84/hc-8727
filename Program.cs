using HotChocolate.Subscriptions;
using StackExchange.Redis;

namespace SubscriptionBug;

public static class Program
{
    public static void Main(string[] args)
    {

        var builder = WebApplication.CreateBuilder(args);

        // Set your redis connection string accordingly
        builder.Services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect("localhost"));

        builder.AddGraphQL()
            .ModifyRequestOptions(x => x.IncludeExceptionDetails = true)
            .AddRedisSubscriptions(
                new SubscriptionOptions()
                {
                    TopicPrefix = "myservice"
                })
            .AddQueryType<Query>()
            .AddMutationType<Mutation>()
            .AddSubscriptionType<Subscription>();

        var app = builder.Build();

        app.MapGraphQL();
        app.RunWithGraphQLCommands(args);
    }

    public record Book(string Title);

    public class Query
    {
        public Book GetBook() => new Book("C# in depth.");
    }

    public class Mutation
    {
        public async Task<Book> AddBook(Book book, ITopicEventSender eventSender)
        {
            await eventSender.SendAsync(nameof(Subscription.BookAdded), book);
            return book;
        }
    }

    public class Subscription
    {
        [Subscribe]
        public Book BookAdded([EventMessage] Book book) => book;
    }
}