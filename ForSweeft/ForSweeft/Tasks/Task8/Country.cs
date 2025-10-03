using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using ForSweeft.Tasks.Task8;

namespace ForSweeft.Task8
{
    public class Country
    {
        [JsonPropertyName("name")]
        public NameInfo Name { get; set; }

        [JsonPropertyName("region")]
        public string Region { get; set; }

        [JsonPropertyName("subregion")]
        public string Subregion { get; set; }

        [JsonPropertyName("latlng")]
        public List<double> LatLng { get; set; }

        [JsonPropertyName("area")]
        public double? Area { get; set; }

        [JsonPropertyName("population")]
        public long? Population { get; set; }
    }
}