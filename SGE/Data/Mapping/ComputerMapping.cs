using Mapster;
using SGE.Data.Enums;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.ViewModels;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeo de las computadoras (<see cref="Computer"/>, de escritorio o netbook → <see cref="ComputerViewModel"/>).
    /// Lo usa ComputerService con ProjectToType. Type, Status, DeviceName y OperatingSystem coinciden por nombre.
    /// </summary>
    public class ComputerMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Computer, ComputerViewModel>()
                // Mapster compara nombres de forma exacta: «ID» del view model no coincide con «Id»
                .Map(dest => dest.ID, src => src.Id)
                // Imagen según el tipo de computadora
                .Map(dest => dest.Logo, src => src.Type == TypeComputer.Computer ? "Images/Logo_Desktop.png" : "Images/Logo_Netbook.png");
        }
    }
}
