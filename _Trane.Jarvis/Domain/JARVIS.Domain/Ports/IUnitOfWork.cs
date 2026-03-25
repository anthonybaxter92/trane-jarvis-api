using JARVIS.Domain.Ports.Repositories;

namespace JARVIS.Domain.Ports;

/// <summary>
/// IUnitOfWork
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
	/// <summary>
	/// BeginTransaction
	/// </summary>
	/// <returns></returns>
	Task BeginTransaction();


	/// <summary>
	/// Commit
	/// </summary>
	/// <returns></returns>
	Task Commit();

	/// <summary>
	/// Rollback
	/// </summary>
	/// <returns></returns>
	Task Rollback();

    /// <summary>
    /// NetworkRepository
    /// </summary>
    INetworkRepository NetworkRepository { get; }

    /// <summary>
    /// EquipmentRepository
    /// </summary>
    IEquipmentRepository EquipmentRepository { get; }

    /// <summary>
    /// EmployeeRepository
    /// </summary>
    IEmployeeRepository EmployeeRepository { get; }

    /// <summary>
    /// AssignmentRepository
    /// </summary>
    IAssignmentRepository AssignmentRepository { get; }

    /// <summary>
    /// OrderRepository
    /// </summary>
	IOrderRepository OrderRepository { get; }

    /// <summary>
    /// CatalogRepository
    /// </summary>
    ICatalogRepository CatalogRepository { get; }


    /// <summary>
    /// NotifyRepository
    /// </summary>
    INotifyRepository NotifyRepository { get; }
}
