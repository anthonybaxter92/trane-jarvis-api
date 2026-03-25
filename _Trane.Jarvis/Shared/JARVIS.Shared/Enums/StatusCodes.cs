namespace JARVIS.Shared.Enums;

public enum StatusCodes
{
    Status200OK = 200,
    Status500 = 500,
    Status404NotFound = 404,
    Status401Unauthorized = 401,
    Status400BadRequest = 501
}
public static class ReasonPhrases
{
    // Diccionario de códigos de estado y sus frases
    private static readonly Dictionary<int, string> _reasonPhrases = new Dictionary<int, string>
    {
        { 200, "OK" },
        { 400, "Bad Request" },
        { 401, "Unauthorized" },
        { 404, "Not Found" },
        { 500, "Internal Server Error" },
        // Añadir más códigos de estado según sea necesario
    };

    // Método para obtener la frase correspondiente a un código de estado
    public static string GetReasonPhrase(StatusCodes statusCode)
    {
        if (_reasonPhrases.ContainsKey((int)statusCode))
        {
            return _reasonPhrases[(int)statusCode];
        }

        // Si el código no está en el diccionario, devuelve una descripción genérica
        return "Unknown Status";
    }
}
