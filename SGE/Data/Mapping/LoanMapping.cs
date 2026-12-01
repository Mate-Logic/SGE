using Mapster;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan;
using SGE.Data.ViewModels;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeo de los préstamos (<see cref="NetbookLoan"/> e <see cref="ItemLoan"/> → <see cref="LoanViewModel"/>).
    /// Hay una regla por tipo porque LoanService proyecta cada tipo por separado
    /// (OfType&lt;NetbookLoan&gt;() / OfType&lt;ItemLoan&gt;()) y cada uno tiene su propia colección.
    /// Id, Type, Status, fechas, horas y SchoolGrade coinciden por nombre.
    /// Assets e ItemOrientationIds pueden traer repetidos: LoanService los quita en memoria, porque
    /// EF no traduce Distinct dentro de una colección proyectada.
    /// </summary>
    public class LoanMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<NetbookLoan, LoanViewModel>()
                // En el préstamo, Professor es la entidad; en el view model es el Id del profesor
                .Map(dest => dest.Professor, src => src.ProfessorId)
                // Nombres de las netbooks prestadas
                .Map(dest => dest.Assets, src => src.Netbooks.Select(n => n.DeviceName).ToList())
                // Las netbooks no tienen orientación: las gestiona el EMATP responsable de computadoras
                .Ignore(dest => dest.ItemOrientationIds);

            config.NewConfig<ItemLoan, LoanViewModel>()
                // En el préstamo, Professor es la entidad; en el view model es el Id del profesor
                .Map(dest => dest.Professor, src => src.ProfessorId)
                // Nombres de los objetos prestados
                .Map(dest => dest.Assets, src => src.Items.Select(i => (string?)i.Name).ToList())
                // Orientación (depósito) de cada objeto: define qué EMATP gestiona el préstamo
                .Map(dest => dest.ItemOrientationIds, src => src.Items.Select(i => i.OrientationId).ToList());
        }
    }
}
