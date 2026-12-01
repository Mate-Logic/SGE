using Mapster;
using SGE.Data.DTOs;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.ViewModels;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeos de las computadoras (<see cref="Computer"/>: de escritorio o netbook).
    /// Entidad → DTO: lo usa ComputerService con ProjectToType, así que cada expresión se traduce a SQL.
    /// Los datos propios de cada tipo se leen con «src is Desktop ? ((Desktop)src)... : ...»: EF lo
    /// traduce con el discriminador (TPH), sin traer la entidad entera.
    /// DTO ↔ view model: lo usan las pantallas con IMapper.
    /// </summary>
    public class ComputerMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Listados. Type, Status, DeviceName y OperatingSystem coinciden por nombre.
            config.NewConfig<Computer, ComputerDto>()
                .Map(dest => dest.LocationId, src => src is Desktop ? ((Desktop)src).LocationId : null)
                .Map(dest => dest.LocationName, src => src is Desktop && ((Desktop)src).Location != null ? ((Desktop)src).Location!.Name : null);

            // DTO → view model. Logo es calculado (solo get) y Mapster lo ignora.
            config.NewConfig<ComputerDto, ComputerViewModel>()
                // Mapster compara nombres de forma exacta: «ID» del view model no coincide con «Id»
                .Map(dest => dest.ID, src => src.Id);

            // Detalle (gestión y página pública del QR): del salón solo se trae el nombre
            config.NewConfig<Computer, ComputerDetailsDto>()
                .Map(dest => dest.TypeStorage, src => src.typeStorage)
                .Map(dest => dest.LocationName, src => src is Desktop && ((Desktop)src).Location != null ? ((Desktop)src).Location!.Name : null)
                .Map(dest => dest.Model, src => src is Netbook ? ((Netbook)src).Model : null)
                // Disponible: netbook que no está prestada (ningún préstamo la tiene afuera)
                .Map(dest => dest.IsAvailable, src => src is Netbook
                    && !((Netbook)src).LoanAssets.Any(a => a.DeliveredAt != null && a.ReturnedAt == null));

            // Formulario de edición
            config.NewConfig<Computer, ComputerFormDto>()
                .Map(dest => dest.TypeStorage, src => src.typeStorage)
                .Map(dest => dest.LocationId, src => src is Desktop ? ((Desktop)src).LocationId : null)
                .Map(dest => dest.Model, src => src is Netbook ? ((Netbook)src).Model : null);

            // DTO → entidad (alta y edición). El Id nunca se toma del formulario.
            config.NewConfig<ComputerFormDto, Desktop>()
                .Ignore(dest => dest.Id)
                .Map(dest => dest.typeStorage, src => src.TypeStorage);

            config.NewConfig<ComputerFormDto, Netbook>()
                .Ignore(dest => dest.Id)
                .Map(dest => dest.typeStorage, src => src.TypeStorage);
        }
    }
}
