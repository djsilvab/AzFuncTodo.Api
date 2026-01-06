using System;
using AzFuncTodo.Api.Modelos;
using Azure.Storage.Queues.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace AzFuncTodo.Api;

public class ProcesarEmails
{
    private readonly ILogger<ProcesarEmails> _logger;

    public ProcesarEmails(ILogger<ProcesarEmails> logger)
    {
        _logger = logger;
    }

    [Function(nameof(ProcesarEmails))]
    public void Run([QueueTrigger("envio-emails", Connection = "AzureStorage")] QueueMessage message)
    {
        _logger.LogInformation("C# Queue trigger function processed: {messageText}", message.MessageText);

        var modeloEmail = System.Text.Json.JsonSerializer.Deserialize<ModeloEmail>(message.MessageText);
        _logger.LogInformation("Correo: {correo}", modeloEmail?.Correo);
        _logger.LogInformation("Asunto: {asunto}", modeloEmail?.Asunto);
        _logger.LogInformation("Cuerpo: {cuerpo}", modeloEmail?.Cuerpo);
    }
}