using Azure;
using Azure.AI.OpenAI;
using Azure.Identity;
using ChatApp1.Components;
using ChatApp1.Services;
using ChatApp1.Services.Ingestion;
using Microsoft.Extensions.AI;
using System.ClientModel;
using webexwebapp;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

// You will need to set the endpoint and key to your own values
// You can do this using Visual Studio's "Manage User Secrets" UI, or on the command line:
//   cd this-project-directory
//   dotnet user-secrets set AzureOpenAI:Endpoint https://YOUR-DEPLOYMENT-NAME.openai.azure.com

// Register SlackHttpClient for DI
builder.Services.AddHttpClient<ISlackHttpClient, SlackHttpClient>();
// Register SlackApi for DI
builder.Services.AddScoped<SlackApi>();

var azureOpenAi = new AzureOpenAIClient(
    new Uri(builder.Configuration["AzureOpenAI:Endpoint"] ?? throw new InvalidOperationException("Missing configuration: AzureOpenAi:Endpoint. See the README for details.")),
    new ApiKeyCredential(builder.Configuration["AzureOpenAI:ApiKey"]));
var chatClient = azureOpenAi.GetChatClient(builder.Configuration["AzureOpenAI:ChatDeploymentModel"]).AsIChatClient();
var embeddingGenerator = azureOpenAi.GetEmbeddingClient(builder.Configuration["AzureOpenAI:EmbeddingDeploymentModel"]).AsIEmbeddingGenerator();

var sqlServerConnectionString = builder.Configuration["ConnectionStrings:SqlServer"]
    ?? throw new InvalidOperationException("Missing SQL Server connection string.");


//var vectorStorePath = Path.Combine(AppContext.BaseDirectory, "vector-store1.db");
//var vectorStoreConnectionString = $"Data Source={vectorStorePath}";
builder.Services.AddSqlServerCollection<string, IngestedChunk>("data-chatapp1-chunks", sqlServerConnectionString);
builder.Services.AddSqlServerCollection<string, IngestedDocument>("data-chatapp1-documents", sqlServerConnectionString);


//var sqlServerConnectionString = builder.Configuration.GetConnectionString("SqlServer")
//    ?? throw new InvalidOperationException("Missing SQL Server connection string.");
//builder.Services.AddSqlServerCollection<string, IngestedChunk>(
//    "data-chatapp1-chunks", sqlServerConnectionString);

//builder.Services.AddSqlServerCollection<string, IngestedDocument>(
//    "data-chatapp1-documents", sqlServerConnectionString);


builder.Services.AddScoped<DataIngestor>();
builder.Services.AddSingleton<SemanticSearch>();
builder.Services.AddChatClient(chatClient).UseFunctionInvocation().UseLogging();
builder.Services.AddEmbeddingGenerator(embeddingGenerator);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.UseStaticFiles();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// By default, we ingest PDF files from the /wwwroot/Data directory. You can ingest from
// other sources by implementing IIngestionSource.
// Important: ensure that any content you ingest is trusted, as it may be reflected back
// to users or could be a source of prompt injection risk.
//await DataIngestor.IngestDataAsync(
//    app.Services,
//    new PDFDirectorySource(Path.Combine(builder.Environment.WebRootPath, "Data")));

//await DataIngestor.IngestDataAsync(
//    app.Services,
//    new DocDirectorySource(Path.Combine(builder.Environment.WebRootPath, "Data")));


//await DataIngestor.IngestDataAsync(
//    app.Services,
//    new SlackSource(Path.Combine(builder.Environment.WebRootPath, "Data")));
app.Run();
