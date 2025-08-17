
using System.Reflection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using CQRSProject.Commands;
using CQRSProject.Queries;

// Setup DI
var services = new ServiceCollection();
services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
var provider = services.BuildServiceProvider();
var mediator = provider.GetRequiredService<IMediator>();

// Send a command
var createResult = await mediator.Send(new CreateItemCommand("SampleItem"));
Console.WriteLine(createResult);

// Send a query
var getResult = await mediator.Send(new GetItemQuery("SampleItem"));
Console.WriteLine(getResult);
