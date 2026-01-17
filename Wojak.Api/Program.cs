using Microsoft.EntityFrameworkCore;
using Wojak.Api.Extensions;
using Wojak.Api.Middlewares;
using Wojak.Application.Extensions;
using Wojak.Application.Hubs;
using Wojak.Application.Services.Map;
using Wojak.Domain.Entities;
using Wojak.Infrastructure.Extensions;
using Wojak.Infrastructure.Persistance;
using Wojak.Infrastructure.Repositories.Friend;
using Wojak.Infrastructure.Repositories.Map;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.AddPresentation();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddScoped<IFriendRequestRepository, FriendRequestRepository>();
builder.Services.AddScoped<IUserFriendRepository, UserFriendRepository>();
builder.Services.AddScoped<IMapRepository, MapRepository>();
builder.Services.AddScoped<IPinRepository, PinRepository>();
builder.Services.AddScoped<IMapService, MapService>();
var app = builder.Build();

//SG.g5wL - ZE6Qk6TU_KLuq2 - EA.orSb - EkPSQbwoOWJPfHw1ke0kTjLyZA0cOrN2fvVFTg

// Swagger 
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGroup("api/identity").MapIdentityApi<User>();
app.MapHub<ChatHub>("chatHub");
app.UseCors("ReactJSDomain");


app.Run();
