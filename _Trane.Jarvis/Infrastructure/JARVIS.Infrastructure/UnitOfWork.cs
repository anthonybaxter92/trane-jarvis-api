using JARVIS.Domain.Ports;
using JARVIS.Domain.Ports.Repositories;
using JARVIS.Infrastructure.Repositories;
using JARVIS.Infrastructure.MSSQL;

namespace JARVIS.Infrastructure;

/// <summary>
/// UnitOfWork
/// </summary>
public class UnitOfWork : UnitOfWorkBase, IUnitOfWork
{

	/// <summary>
	/// UnitOfWork
	/// </summary>
	/// <param name="context"></param>
	public UnitOfWork(DataContext context) : base(context)
	{
		NetworkRepository = new NetworkRepository(context);
        EmployeeRepository = new EmployeeRepository(context);
		AssignmentRepository = new AssignmentRepository(context);
		OrderRepository = new OrderRepository(context);
        EquipmentRepository = new EquipmentRepository(context);
        CatalogRepository = new CatalogRepository(context);
        NotifyRepository = new NotifyRepository(context);

    }
    /// <summary>
    /// NetworkRepository
    /// </summary>
    public INetworkRepository NetworkRepository { get; private set; }

    /// <summary>
    /// EquipmentRepository
    /// </summary>
    public IEquipmentRepository EquipmentRepository { get; private set; }

    /// <summary>
    /// EmployeeRepository
    /// </summary>
    public IEmployeeRepository EmployeeRepository { get; private set; }

    /// <summary>
    /// AssignmentRepository
    /// </summary>
    public IAssignmentRepository AssignmentRepository { get; private set; }

    /// <summary>
    /// OrderRepository
    /// </summary>
    public IOrderRepository OrderRepository { get; private set; }
    
    /// <summary>
    /// CatalogRepository
    /// </summary>
    public ICatalogRepository CatalogRepository { get; private set; }

    /// <summary>
    /// NofityRepository
    /// </summary>
    public INotifyRepository NotifyRepository { get; private set; }


}
