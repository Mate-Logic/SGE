using Mapster;
using SGE.Data.DTOs;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeos de los préstamos (<see cref="Loan"/>, <see cref="LoanAsset"/> y <see cref="LoanEvent"/>).
    /// Entidad → DTO: lo usan LoanService y LoanDeskService con ProjectToType, así que cada expresión se
    /// traduce a SQL. Los DTO coinciden por nombre con sus view models.
    /// Las propiedades que dependen de la hora actual (IsOverdue, IsExpired) las calcula el servicio.
    /// </summary>
    public class LoanMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Loan, LoanDto>()
                .Map(dest => dest.ProfessorName, src => src.Professor.Name + " " + src.Professor.Surname)
                // Entregadas sin contar las que se cambiaron por otra, y cuántas volvieron
                .Map(dest => dest.DeliveredCount, src => src.Assets.Count(a => a.DeliveredAt != null && !a.WasSwapped))
                .Map(dest => dest.ReturnedCount, src => src.Assets.Count(a => a.DeliveredAt != null && !a.WasSwapped && a.ReturnedAt != null))
                // Objetos reservados o entregados (en los de netbooks, la lista sale vacía)
                .Map(dest => dest.AssetNames, src => src.Assets
                    .Where(a => a.Item != null && !a.WasSwapped)
                    .Select(a => a.Item!.Name + " (" + a.Item.Code + ")").ToList())
                .Map(dest => dest.ItemOrientationIds, src => src.Assets
                    .Where(a => a.Item != null)
                    .Select(a => a.Item!.OrientationId).ToList())
                .Ignore(dest => dest.IsOverdue)
                .Ignore(dest => dest.IsExpired);

            config.NewConfig<LoanAsset, LoanAssetDto>()
                .Map(dest => dest.Name, src => src.Netbook != null ? (src.Netbook.DeviceName ?? "")
                    : src.Item != null ? src.Item.Name + " (" + src.Item.Code + ")" : "");

            config.NewConfig<Loan, LoanDetailsDto>()
                // Assets y Events coinciden por nombre (LoanService los ordena después de la consulta)
                .Map(dest => dest.ProfessorName, src => src.Professor.Name + " " + src.Professor.Surname)
                .Ignore(dest => dest.IsOverdue);

            // Prestadas: lo que está afuera, con quién lo tiene
            config.NewConfig<LoanAsset, OutAssetDto>()
                .Map(dest => dest.AssetId, src => src.Id)
                .Map(dest => dest.Name, src => src.Netbook != null ? (src.Netbook.DeviceName ?? "")
                    : src.Item != null ? src.Item.Name + " (" + src.Item.Code + ")" : "")
                .Map(dest => dest.ProfessorName, src => src.Loan.Professor.Name + " " + src.Loan.Professor.Surname)
                .Map(dest => dest.SchoolGrade, src => src.Loan.SchoolGrade)
                .Map(dest => dest.RequiredDate, src => src.Loan.RequiredDate)
                .Map(dest => dest.FinishTime, src => src.Loan.FinishTime)
                .Map(dest => dest.ItemOrientationId, src => src.Item != null ? src.Item.OrientationId : null)
                .Ignore(dest => dest.IsOverdue);

            // Historial de una netbook
            config.NewConfig<LoanAsset, NetbookHistoryDto>()
                .Map(dest => dest.RequiredDate, src => src.Loan.RequiredDate)
                .Map(dest => dest.ProfessorName, src => src.Loan.Professor.Name + " " + src.Loan.Professor.Surname)
                .Map(dest => dest.SchoolGrade, src => src.Loan.SchoolGrade);

            // Netbooks u objetos disponibles para entregar o cambiar
            config.NewConfig<Netbook, AvailableAssetDto>()
                .Map(dest => dest.Name, src => src.DeviceName ?? "");
            config.NewConfig<ReturnableItem, AvailableAssetDto>()
                .Map(dest => dest.Name, src => src.Name + " (" + src.Code + ")");

            // Inventario de netbooks: la situación (prestada, a quién) la completa LoanDeskService
            config.NewConfig<Netbook, NetbookStatusDto>()
                .Ignore(dest => dest.OutLoanId!)
                .Ignore(dest => dest.OutProfessorName!)
                .Ignore(dest => dest.OutSchoolGrade!)
                .Ignore(dest => dest.OutDate!)
                .Ignore(dest => dest.OutUntil!)
                .Ignore(dest => dest.IsOverdue);

            // Formularios (view model → DTO) coinciden por nombre. El profesor, el estado y el historial
            // los pone el servicio.
        }
    }
}
