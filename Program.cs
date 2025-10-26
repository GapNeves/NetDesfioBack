using Microsoft.EntityFrameworkCore;
using NetDesafio.API.Data;
using NetDesafio.API.Models;
using NetDesafio.API.DTOs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<NetDesafioDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options => 
{
    options.AddPolicy("AllowFrontend", policy => 
    {
        policy.WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AllowFrontend");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

// Endpoint simples para testar apenas a conexão
app.MapGet("/test-connection", async (NetDesafioDbContext context) =>
{
    try
    {
        var canConnect = await context.Database.CanConnectAsync();
        
        if (canConnect)
        {
            return Results.Ok(new
            {
                success = true,
                message = "Conexão com o banco de dados estabelecida com sucesso!",
                server = "netdesafio-server.database.windows.net",
                database = "NetDesafioDB",
                timestamp = DateTime.Now
            });
        }
        else
        {
            return Results.BadRequest(new
            {
                success = false,
                message = "Não foi possível conectar ao banco de dados",
                timestamp = DateTime.Now
            });
        }
    }
    catch (Exception ex)
    {
        return Results.Problem(
            detail: $"Erro de conexão: {ex.Message}",
            statusCode: 500,
            title: "Erro de Conexão"
        );
    }
})
.WithName("TestConnection");

// Endpoint POST para criar múltiplos leads (array)
app.MapPost("/bulk-leads", async (NetDesafioDbContext context, List<LeadCreateDto> leads) =>
{
    try
    {
        if (leads == null || !leads.Any())
        {
            return Results.BadRequest(new
            {
                success = false,
                message = "Lista de leads é obrigatória",
                timestamp = DateTime.Now
            });
        }

        var createdLeads = new List<object>();
        
        foreach (var leadDto in leads)
        {
            var lead = new LeadsModel
            {
                ContactFirstName = leadDto.ContactFirstName,
                Suburb = leadDto.Suburb,
                Category = leadDto.Category,
                Description = leadDto.Description,
                Price = leadDto.Price,
                ContactFullName = leadDto.ContactFullName,
                PhoneNumber = leadDto.PhoneNumber,
                ContactEmail = leadDto.ContactEmail,
                Status = leadDto.Status,
                DateCreated = DateTime.Now
            };

            context.LeadsModels.Add(lead);
            createdLeads.Add(new
            {
                leadId = lead.Id,
                contactFirstName = lead.ContactFirstName,
                contactFullName = lead.ContactFullName
            });
        }

        await context.SaveChangesAsync();

        return Results.Created("/bulk-leads", new
        {
            success = true,
            message = $"{leads.Count} leads criados com sucesso!",
            totalCreated = leads.Count,
            leads = createdLeads,
            timestamp = DateTime.Now
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            detail: $"Erro ao criar leads: {ex.Message}",
            statusCode: 500,
            title: "Erro ao Criar Leads"
        );
    }
})
.WithName("BulkLeads");

// Endpoint para listar registros de teste
app.MapGet("/leads", async (NetDesafioDbContext context) =>
{
    try
    {
        var records = await context.LeadsModels.ToListAsync();
        return Results.Ok(new
        {
            success = true,
            count = records.Count,
            records = records
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            detail: $"Erro ao buscar registros: {ex.Message}",
            statusCode: 500,
            title: "Erro de Consulta"
        );
    }
})
.WithName("GetLeads");

// Endpoint para atualizar um lead
app.MapPatch("/leads/{id}", async (int id, LeadUpdateDto updateDto, NetDesafioDbContext context) =>
{
    try
    {
        var lead = await context.LeadsModels.FindAsync(id);
        
        if (lead == null)
        {
            return Results.NotFound(new
            {
                success = false,
                message = "Lead não encontrado"
            });
        }

        if (updateDto.ContactFirstName != null)
            lead.ContactFirstName = updateDto.ContactFirstName;
        if (updateDto.Suburb != null)
            lead.Suburb = updateDto.Suburb;
        if (updateDto.Category != null)
            lead.Category = updateDto.Category;
        if (updateDto.Description != null)
            lead.Description = updateDto.Description;
        if (updateDto.Price.HasValue)
            lead.Price = updateDto.Price.Value;
        if (updateDto.ContactFullName != null)
            lead.ContactFullName = updateDto.ContactFullName;
        if (updateDto.PhoneNumber != null)
            lead.PhoneNumber = updateDto.PhoneNumber;
        if (updateDto.ContactEmail != null)
            lead.ContactEmail = updateDto.ContactEmail;
        if (updateDto.Status.HasValue)
            lead.Status = updateDto.Status.Value;

        await context.SaveChangesAsync();

        return Results.Ok(new
        {
            success = true,
            message = "Lead atualizado com sucesso",
            lead = lead
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            detail: $"Erro ao atualizar lead: {ex.Message}",
            statusCode: 500,
            title: "Erro na Atualização"
        );
    }
})
.WithName("UpdateLead");


app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
