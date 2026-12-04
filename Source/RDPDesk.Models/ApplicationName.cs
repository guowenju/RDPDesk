using System.Text.Json.Serialization;
namespace RDPDesk.Models;
[JsonConverter(typeof(ApplicationNameJsonConverter))]
public enum ApplicationName { None = 0, RemoteDesktop = 9 }
