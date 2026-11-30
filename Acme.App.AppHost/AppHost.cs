using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);
    
var db = postgres.AddDatabase("acme");

var api = builder.AddProject<Acme_App_Api>("api")
    .WithUrlForEndpoint("https", static u =>
    {
        u.Url = "/scalar";
        u.DisplayText = "Scalar UI";
    })
    .WithReference(db)
    .WaitFor(db);

builder.AddViteApp("web", "../web")
    .WithReference(api)
    .WaitFor(api)
    .WithHttpEndpoint(env: "PORT"); // Use Aspire's default port

builder.Build().Run();
