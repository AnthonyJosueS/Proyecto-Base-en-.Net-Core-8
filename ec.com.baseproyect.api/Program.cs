using ec.com.baseproyect.auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Inyeccion de dependencias de proyecto Core
builder.Services.AddAuthDependencies(builder.Configuration);
builder.Services.AddCoreDependencies(builder.Configuration);

//Configuracion de Swagger con Autenticacion JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    string nameSecurityDefinition = "Bearer";
    //Definimos el esquema de seguridad en el que Swaggerr debe mostrar y pedir el token en la interfaz
    OpenApiSecurityScheme securityScheme = new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,  // El token se envía en el Header de la petición
        Name = "Authorization",         // Nombre del Header donde se envía el token
        Type = SecuritySchemeType.Http, // Indica que el tipo de seguridad es HTTP
        Scheme = "bearer",              // Esquema de autenticación Bearer (JWT)
        BearerFormat = "JWT",           // Formato del token, en este caso JWT
        Description = "Ingresa el token anteponiendo primero la palabra 'Bearer'"
    };

    //Este requerimiento de seguridad le indica a Swagger que para acceder a los endpoints
    //necesita cumplir el requisito de tener un Bearer Token
    OpenApiSecurityRequirement securityRequirement = new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = nameSecurityDefinition
                }
            }, 
            new string[] { } 
        }
    };

    //Documentamos la informacion general de nuestra API
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Mi API", Version = "v1"});
    //Agregamos el esquema de seguridad que acabamos de configurar
    options.AddSecurityDefinition(nameSecurityDefinition, securityScheme);
    // Agregamos el requerimiento de seguridad a la documentación
    options.AddSecurityRequirement(securityRequirement);
});



builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                                        //ASIMETRIC VALIDATION
                    string publicKey = builder.Configuration["Jwt:PublicKey"];
                    RSA rsa = RSA.Create();
                    rsa.ImportFromPem(publicKey.ToCharArray());

                    string Issuer = builder.Configuration["Jwt:Issuer"] ?? string.Empty;
                    string Audience = builder.Configuration["Jwt:Audience"] ?? string.Empty;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = Issuer,
                        ValidAudience = Audience,
                        IssuerSigningKey = new RsaSecurityKey(rsa)
                    };
                });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
