var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.UserService>("userservice");

builder.AddProject<Projects.PostService>("postservice");

builder.AddProject<Projects.MessageService>("messageservice");

builder.AddProject<Projects.NotificationService>("notificationservice");

builder.AddProject<Projects.GroupService>("groupservice");

builder.AddProject<Projects.FileService>("fileservice");

builder.AddProject<Projects.SearchService>("searchservice");

builder.AddProject<Projects.ApiGateway>("apigateway");

builder.Build().Run();
