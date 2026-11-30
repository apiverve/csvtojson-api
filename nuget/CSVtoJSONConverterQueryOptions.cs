using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.CSVtoJSONConverter
{
    /// <summary>
    /// Query options for the CSV to JSON Converter API
    /// </summary>
    public class CSVtoJSONConverterQueryOptions
    {
        /// <summary>
        /// The CSV data to convert to JSON
        /// </summary>
        [JsonProperty("csv")]
        public string Csv { get; set; }

        /// <summary>
        /// The delimiter used in the CSV. When omitted, it is detected from the header line (comma, semicolon, tab or pipe), so European Excel exports with ; work as-is
        /// </summary>
        [JsonProperty("delimiter")]
        public string Delimiter { get; set; }

        /// <summary>
        /// Whether the first row contains column headers (default: true)
        /// </summary>
        [JsonProperty("has_header")]
        public bool? Has_header { get; set; }
    }
}
