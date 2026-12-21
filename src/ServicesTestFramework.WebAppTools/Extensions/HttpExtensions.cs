using System.Net;
using System.Text;
using System.Text.Json;

namespace ServicesTestFramework.WebAppTools.Extensions;

public static class HttpExtensions
{
    private static JsonSerializerOptions SerializerOptions { get; } = new JsonSerializerOptions(JsonSerializerDefaults.Web);

    public static string ToJson(this object obj) =>
        JsonSerializer.Serialize(obj, SerializerOptions);

    public static T ReadAs<T>(this string json) =>
        JsonSerializer.Deserialize<T>(json, SerializerOptions);

    public static async Task<T> ReadAs<T>(this HttpContent content)
    {
        var json = await content.ReadAsStringAsync().ConfigureAwait(false);

        return json.ReadAs<T>();
    }

    public static StringContent ToHttpContent(this object obj)
    {
        var json = obj.ToJson();

        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    public static HttpResponseMessage ToHttpResponseMessage(this object contentObject, HttpStatusCode statusCode) =>
        new HttpResponseMessage(statusCode) { Content = contentObject.ToHttpContent() };

    public static HttpResponseMessage ToOKResponseMessage(this object contentObject) =>
        contentObject.ToHttpResponseMessage(HttpStatusCode.OK);

    public static HttpResponseMessage ToBadRequestResponseMessage(this object contentObject) =>
        contentObject.ToHttpResponseMessage(HttpStatusCode.BadRequest);
}
