using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Domain.entities
{
    public class CommonResponse<T>
    {
            public bool Success { get; set; }

            public int StatusCode { get; set; }

            public string Message { get; set; }

            public T? Data { get; set; }
    }
}
