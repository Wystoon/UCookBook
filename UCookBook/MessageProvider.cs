using System.Text.Json;

namespace UCookBook;

public static class MessageProvider
{
    public static string GetMessageFromJson(string messageKey)
    {
        const string fileName = "DialogMessages.json";
        var messages = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(fileName))!;
        if (messages.TryGetValue(messageKey, out var message))
        {
            return message;
        }

        throw new ArgumentOutOfRangeException(nameof(messageKey), "Couldn't find the message for given key.");
    }
}