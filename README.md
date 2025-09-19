# hc-8727

https://github.com/ChilliCream/graphql-platform/issues/8727

- `docker compose up --detach`
- `dotnet run`
- Open http://localhost:5095/graphql
- Run (tab 1):
    ```graphql
    subscription {
        bookAdded {
            title
        }
    }
    ```
- Run (tab 2):
    ```graphql
    mutation {
        addBook(book: { title: "test" }) {
            title
        }
    }
    ```
- Cancel subscription and repeat the process a few times.
- See the exception:
    ```yaml
    errors:
      - message: Unexpected Execution Error
        extensions:
          message: Exception of type 'HotChocolate.Subscriptions.CannotSubscribeException'
            was thrown.
          stackTrace: "   at
            HotChocolate.Subscriptions.DefaultPubSub.SubscribeAsync[TMessage](String
            topicName, Nullable`1 bufferCapacity, Nullable`1 bufferFullMode,
            CancellationToken cancellationToken)\r

            \   at
            HotChocolate.Types.SubscribeAttribute.<>c__DisplayClass12_0`1.<<CreateS\
            ubscribeResolver>b__0>d.MoveNext()\r

            --- End of stack trace from previous location ---\r

            \   at
            HotChocolate.Execution.Processing.SubscriptionExecutor.Subscription.Sub\
            scribeAsync()\r

            \   at
            HotChocolate.Execution.Processing.SubscriptionExecutor.Subscription.Sub\
            scribeAsync(ObjectPool`1 operationContextPool, QueryExecutor
            queryExecutor, IRequestContext requestContext, ObjectType
            subscriptionType, ISelectionSet rootSelections, Func`1
            resolveQueryRootValue, IExecutionDiagnosticEvents diagnosticsEvents)\r

            \   at
            HotChocolate.Execution.Processing.SubscriptionExecutor.ExecuteAsync(IRe\
            questContext requestContext, Func`1 resolveQueryValue)"
    ```
