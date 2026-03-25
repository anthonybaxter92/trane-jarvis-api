namespace JARVIS.Shared.Config;

/// <summary>
/// ConfigParams
/// </summary>
public class ConfigParams
{
    /// <summary>
    /// DB_ConnectionString
    /// </summary>
    public string DB_ConnectionString { get; set; } = string.Empty;

	/// <summary>
	/// ItemResultsUrl
	/// </summary>
	public string ItemResultsUrl { get; set; } = null!;

    public int TokenValidityDays { get; set; }
    public object OpenAIApiKey { get; set; } = null!;
}
