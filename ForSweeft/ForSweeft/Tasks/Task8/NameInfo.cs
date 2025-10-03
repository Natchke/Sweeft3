using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ForSweeft.Tasks.Task8
{
    public class NameInfo
    {
        [JsonPropertyName("common")]
        public string Common { get; set; }
    }
}
