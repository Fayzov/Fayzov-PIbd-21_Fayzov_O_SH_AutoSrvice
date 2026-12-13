using Unity;
using AutoService.Repositories.Interfaces;
using AutoService.Repositories.Stubs;

namespace AutoService
{
    public static class ContainerConfig
    {
        public static IUnityContainer Configure()
        {
            var container = new UnityContainer();

            container.RegisterSingleton<IClientRepository, ClientRepositoryStub>();
            container.RegisterSingleton<IMechanicRepository, MechanicRepositoryStub>();
            container.RegisterSingleton<ICarRepository, CarRepositoryStub>();
            container.RegisterSingleton<IWorkTypeRepository, WorkTypeRepositoryStub>();
            container.RegisterSingleton<ICarPartRepository, CarPartRepositoryStub>();
            container.RegisterSingleton<IAppointmentRepository, AppointmentRepositoryStub>();
            container.RegisterSingleton<IPerformedWorkRepository, PerformedWorkRepositoryStub>();
            container.RegisterSingleton<IUsedPartRepository, UsedPartRepositoryStub>();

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
