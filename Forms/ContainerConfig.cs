using Serilog;
using Unity;
using AutoService.Data;
using AutoService.Repositories.Implementations;
using AutoService.Repositories.Interfaces;

namespace AutoService
{
    public static class ContainerConfig
    {
        public static IUnityContainer Configure()
        {
            var container = new UnityContainer();

            container.RegisterInstance<ILogger>(Log.Logger);

            container.RegisterType<DataContext>();

            container.RegisterType<IClientRepository, ClientRepository>();
            container.RegisterType<IMechanicRepository, MechanicRepository>();
            container.RegisterType<ICarRepository, CarRepository>();
            container.RegisterType<IWorkTypeRepository, WorkTypeRepository>();
            container.RegisterType<ICarPartRepository, CarPartRepository>();
            container.RegisterType<IAppointmentRepository, AppointmentRepository>();
            container.RegisterType<IPerformedWorkRepository, PerformedWorkRepository>();
            container.RegisterType<IUsedPartRepository, UsedPartRepository>();

            container.RegisterType<MainForm>();
            container.RegisterType<ClientListForm>();
            container.RegisterType<ClientEditForm>();
            container.RegisterType<MechanicListForm>();
            container.RegisterType<MechanicEditForm>();
            container.RegisterType<CarListForm>();
            container.RegisterType<CarEditForm>();
            container.RegisterType<WorkTypeListForm>();
            container.RegisterType<WorkTypeEditForm>();
            container.RegisterType<CarPartListForm>();
            container.RegisterType<CarPartEditForm>();
            container.RegisterType<AppointmentListForm>();
            container.RegisterType<AppointmentEditForm>();
            container.RegisterType<PerformedWorkListForm>();
            container.RegisterType<PerformedWorkEditForm>();
            container.RegisterType<UsedPartListForm>();
            container.RegisterType<UsedPartEditForm>();

            return container;
        }
    }
}
