using Microsoft.JSInterop;

namespace KarcagS.Blazor.Common
{
    // This class provides an example of how JavaScript functionality can be wrapped
    // in a .NET class for easy consumption. The associated JavaScript module is
    // loaded on demand when first needed.
    //
    // This class can be registered as scoped DI service and then injected into Blazor
    // components for use.

    public class ExampleJsInterop : IAsyncDisposable
    {
        private readonly Lazy<Task<IJSObjectReference?>> moduleTask;

        public ExampleJsInterop(IJSRuntime jsRuntime)
        {
            moduleTask = new(async () =>
            {
                try
                {
                    return await jsRuntime.InvokeAsync<IJSObjectReference>(
                        "import", "./_content/KarcagS.Blazor.Common/exampleJsInterop.js");
                }
                catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException)
                {
                    return null;
                }
            });
        }

        public async ValueTask<string> Prompt(string message)
        {
            var module = await moduleTask.Value;

            if (module is null)
            {
                return string.Empty;
            }

            try
            {
                return await module.InvokeAsync<string>("showPrompt", message);
            }
            catch (Exception e)
            {
                await Console.Error.WriteLineAsync(e.Message);
                return string.Empty;
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (moduleTask.IsValueCreated)
            {
                var module = await moduleTask.Value;
                if (module is not null)
                {
                    await module.DisposeAsync();
                }
            }
        }
    }
}