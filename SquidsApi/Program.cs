
using Scalar.AspNetCore;
using Sqids;
using SquidsApi.SqidExtensions;
using SquidsApi.Exceptions;
using System.Text.Json.Serialization.Metadata;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var sqidsEncoder = new SqidsEncoder<int>(new SqidsOptions
{
    Alphabet = builder.Configuration["Sqids:Alphabet"]!,
    MinLength = builder.Configuration.GetValue<int>("Sqids:MinLength")
});

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.TypeInfoResolver = new DefaultJsonTypeInfoResolver
    {
        Modifiers =
        {
            typeInfo =>
            {
                foreach (var prop in typeInfo.Properties) 
                {
                    if (prop.AttributeProvider?.IsDefined(typeof(SqidAttribute), true) == true)
                    {
                        prop.CustomConverter = new SqidConverterFactory(sqidsEncoder);
                    }
                }
            }
        }
    };
});

builder.Services.AddOpenApi(options => {
    options.AddSchemaTransformer<SqidSchemaFilter>();
});

builder.Services.AddSingleton(sqidsEncoder);
builder.Services.AddExceptionHandler<SqidExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
