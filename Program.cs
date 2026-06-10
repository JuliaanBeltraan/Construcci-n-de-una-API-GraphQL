using AdventureGraphQL.Api.Data;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
// 1) DbContext como FACTORY agrupada: cada resolver obtiene su propia
// instancia de contexto, evitando problemas de concurrencia.
builder.Services.AddPooledDbContextFactory<AdventureWorksContext>(opt =>
opt.UseSqlServer(builder.Configuration.GetConnectionString("AdventureWorks")));
// 2) Servidor GraphQL + capacidades
builder.Services
.AddGraphQLServer()
.AddQueryType<Query>()
.AddMutationType<Mutation>()
.AddSubscriptionType<Subscription>()
.AddInMemorySubscriptions()
.RegisterDbContextFactory<AdventureWorksContext>()
.AddProjections() // permite traducir la selección a SELECT eficientes
.AddFiltering() // habilita where: { ... }
.AddSorting(); // habilita order: { ... }
var app = builder.Build();
app.MapGraphQL(); // expone POST /graphql y el IDE Nitro
app.Run();