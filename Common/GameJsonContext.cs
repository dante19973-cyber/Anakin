using System.Text.Json.Serialization;

namespace ConsoleApp3;

/// <summary>
/// Контекст серіалізації JSON. Код для читання й запису потрібних типів генерується
/// під час компіляції (source generator), тому не потрібна рефлексія і все працює
/// навіть при публікації з PublishAot.
/// </summary>
[JsonSourceGenerationOptions(WriteIndented = true, PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(SpriteData))]
[JsonSerializable(typeof(List<ScoreEntry>))]
internal partial class GameJsonContext : JsonSerializerContext
{
}
