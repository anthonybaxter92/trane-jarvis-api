using Azure.Core;
using Dapper;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports.Repositories;
using JARVIS.Infrastructure.MSSQL;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Requests.Employee;
using JARVIS.Shared.Responses;
using JARVIS.Shared.Responses.Employee;

namespace JARVIS.Infrastructure.Repositories;


public partial class EmployeeRepository : IEmployeeRepository
{
    /// <summary>
    /// DataContext
    /// </summary>
    private readonly DataContext _dataContext;


	/// <summary>
	/// ItemRepository
	/// </summary>
	/// <param name="_context"></param>
	public EmployeeRepository(DataContext _context) { _dataContext = _context; }



	#region queries
	/// <summary>
	/// EmployeeGetByEmailAsync
	/// </summary>
	/// <param name="email"></param>
	/// <returns></returns>
    public async Task<EmployeeInformationDTO> EmployeeGetByEmailAsync(EmployeeGetByEmailRequest request)
    {   
        var query = await _dataContext.QuerySingleAsync<EmployeeInformationDTO>(proc_EmployeeGetByEmail, new { Email = request.Email });
         return query;
    }

    /// <summary>
    /// EmployeeRoleUpdAsync
    /// </summary>
    /// <param name="employeeRole"></param>
    /// <returns></returns>
    public async Task<EmployeeUpdateResponse> EmployeeUpdateAsync(EmployeeUpdateRequest entity)
    {
        var parameters = new
        {
            entity.EmployeeId,
            entity.EmployeeName,
            entity.Surname,
            entity.Username,
            entity.Position,
            entity.RoleId,
            entity.DeletedAt
        };

        var query = await _dataContext.QuerySingleAsync<EmployeeUpdateResponse>(proc_EmployeeUpdate, parameters);
        return query;
    }

    /// <summary>
    /// EmployeeCreateAsync
    /// </summary>
    /// <param name="employee"></param>
    /// <returns></returns>
    public async Task<EmployeeCreateResponse> EmployeeInsertAsync(Employee entity)
    {

        var parameters = new
        {
            entity.EmployeeName,
            entity.Surname,
            entity.Username,
            entity.Email,
            entity.Position,
            entity.RoleId,
            entity.DeletedAt
        };

        var query = await _dataContext.QuerySingleAsync<EmployeeCreateResponse>(proc_EmployeeIns, parameters);
        return query;
    }

    public async Task<List<EmployeeDTO>> EmployeeGetAllAsync()
    {
        var query = await _dataContext.QueryAsync<EmployeeDTO>(proc_EmployeeGetAll);
        return query.AsList();

    }

	/// <summary>
	/// EmployeeDeleteAsync
	/// </summary>
	/// <param name="entity"></param>
	/// <returns></returns>
	public async Task<EmployeeDeleteResponse> EmployeeDeleteAsync(EmployeeDeleteRequest entity)
	{
		var parameters = new
		{
			entity.EmployeeId,
			entity.DeletedAt
		};

		var query = await _dataContext.QuerySingleAsync<EmployeeDeleteResponse>(proc_EmployeeDelete, parameters);
		return query;
	}

	/// <summary>
	/// EmployeeGetByIdAsync
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	public async Task<EmployeeProfileResponseDto> EmployeeGetByIdAsync(int id)
	{
		var query = await _dataContext.QuerySingleAsync<EmployeeProfileResponseDto>(proc_EmployeeGetById, new { id });
        return query;
	}
	#endregion



	#region procedures

	/// <summary>
	/// proc_EmployeeGetAll
	/// </summary>
	private const string proc_EmployeeGetAll = "proc_EmployeeGetAll";

    /// <summary>
    /// proc_EmployeeGetByEmail
    /// </summary>
    private const string proc_EmployeeGetByEmail = "proc_EmployeeGetByEmail";

    /// <summary>
    /// proc_EmployeeUpdate
    /// </summary>
    private const string proc_EmployeeUpdate = "proc_EmployeeUpdate";
    /// <summary>
    /// proc_EmployeeIns
    /// </summary>
    private const string proc_EmployeeIns = "proc_EmployeeInsert";
	/// <summary>
	/// proc_EmployeeDelete
	/// </summary>
	private const string proc_EmployeeDelete = "proc_EmployeeDelete";

	/// <summary>
	/// proc_EmployeeGetById
	/// </summary>
	private const string proc_EmployeeGetById = "proc_EmployeeGetById";

	#endregion
}

