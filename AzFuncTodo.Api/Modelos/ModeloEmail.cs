using System;
using System.Collections.Generic;
using System.Text;

namespace AzFuncTodo.Api.Modelos
{
    internal class ModeloEmail
    {
        public required string Correo { get; set; }
        public required string Asunto { get; set; }
        public required string Cuerpo { get; set; }
    }
}
