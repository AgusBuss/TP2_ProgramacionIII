using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PROG_MOVIL_TP2___BUSS;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");

await builder.Build().RunAsync();