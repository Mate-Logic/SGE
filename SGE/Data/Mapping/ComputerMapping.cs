using Mapster;
using SGE.Data.Enums;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.ViewModels;

namespace SGE.Data.Mapping
{
    /// <summary>Mapeo de las computadoras (de escritorio y netbooks).</summary>
    public class ComputerMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Computer, ComputerViewModel>()
                .Map(dest => dest.ID, src => src.Id)
                .Map(dest => dest.Logo, src => src.Type == TypeComputer.Computer ? "Images/Logo_Desktop.png" : "Images/Logo_Netbook.png");
        }
    }
}
