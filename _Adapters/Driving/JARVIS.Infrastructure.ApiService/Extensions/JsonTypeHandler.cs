using System.Data;
using Dapper;
using Newtonsoft.Json;

namespace JARVIS.Infrastructure.ApiService.Extensions;

/// <summary>
/// JsonTypeHandler<T>
/// </summary>
/// <typeparam name="T"></typeparam>
public class JsonTypeHandler<T> : SqlMapper.TypeHandler<T>
{
	/// <summary>
	/// SetValue
	/// </summary>
	/// <param name="parameter"></param>
	/// <param name="value"></param>
	public override void SetValue(IDbDataParameter parameter, T value)
	{
		// Convierte el objeto a JSON antes de almacenarlo en la base de datos
		parameter.Value = value == null ? DBNull.Value : JsonConvert.SerializeObject(value);
		parameter.DbType = DbType.String;
	}

	public override T Parse(object value)
	{
		// Convierte el JSON de la base de datos a un objeto de tipo T
		return (value == null || value == DBNull.Value ? default : JsonConvert.DeserializeObject<T>(value.ToString()!))!;
	}
}

