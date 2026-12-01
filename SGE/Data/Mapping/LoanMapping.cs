using Mapster;
using SGE.Data.DTOs;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan;
using SGE.Data.ViewModels;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeos de los préstamos (<see cref="NetbookLoan"/> e <see cref="ItemLoan"/>).
    /// Hay una regla por tipo porque LoanService proyecta cada tipo por separado
    /// (OfType&lt;NetbookLoan&gt;() / OfType&lt;ItemLoan&gt;()) y cada uno tiene su propia colección.
    /// Id, Type, Status, fechas, horas, SchoolGrade y ProfessorId coinciden por nombre.
    /// Assets e ItemOrientationIds pueden traer repetidos: LoanService los quita en memoria, porque
    /// EF no traduce Distinct dentro de una colección proyectada.
    /// </summary>
    public class LoanMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Listados
            config.NewConfig<NetbookLoan, LoanDto>()
                // Nombres de las netbooks prestadas
                .Map(dest => dest.Assets, src => src.Netbooks.Select(n => n.DeviceName).ToList())
                // Las netbooks no tienen orientación: las gestiona el EMATP responsable de computadoras
                .Ignore(dest => dest.ItemOrientationIds);

            config.NewConfig<ItemLoan, LoanDto>()
                // Nombres de los objetos prestados
                .Map(dest => dest.Assets, src => src.Items.Select(i => (string?)i.Name).ToList())
                // Orientación (depósito) de cada objeto: define qué EMATP gestiona el préstamo
                .Map(dest => dest.ItemOrientationIds, src => src.Items.Select(i => i.OrientationId).ToList());

            config.NewConfig<LoanDto, LoanViewModel>()
                // En el view model, Professor es el Id del profesor
                .Map(dest => dest.Professor, src => src.ProfessorId);

            // Detalle: del profesor solo se trae el nombre completo (no la entidad con sus datos personales).
            // LoanDetailsDto → LoanDetailsViewModel coincide por nombre.
            config.NewConfig<NetbookLoan, LoanDetailsDto>()
                .Map(dest => dest.ProfessorName, src => (src.Professor.Name ?? "") + " " + (src.Professor.Surname ?? ""))
                .Map(dest => dest.Assets, src => src.Netbooks.Select(n => n.DeviceName).ToList());

            config.NewConfig<ItemLoan, LoanDetailsDto>()
                .Map(dest => dest.ProfessorName, src => (src.Professor.Name ?? "") + " " + (src.Professor.Surname ?? ""))
                .Map(dest => dest.Assets, src => src.Items.Select(i => (string?)i.Name).ToList());

            // Pedido: LoanRequestViewModel → LoanRequestDto → préstamo coinciden por nombre (fecha, horas y
            // curso). El profesor, el estado y las netbooks u objetos los pone LoanService.
        }
    }
}
