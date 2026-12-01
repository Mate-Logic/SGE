using Mapster;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan;
using SGE.Data.ViewModels;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeo de los préstamos. LoanViewModel.Professor es el Id del profesor (en el préstamo,
    /// Professor es la entidad), por eso se mapea desde ProfessorId.
    /// </summary>
    public class LoanMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<NetbookLoan, LoanViewModel>()
                .Map(dest => dest.Professor, src => src.ProfessorId)
                .Map(dest => dest.Assets, src => src.Netbooks.Select(n => n.DeviceName).ToList())
                .Ignore(dest => dest.ItemOrientationIds);

            config.NewConfig<ItemLoan, LoanViewModel>()
                .Map(dest => dest.Professor, src => src.ProfessorId)
                .Map(dest => dest.Assets, src => src.Items.Select(i => (string?)i.Name).ToList())
                // Orientación (depósito) de los objetos: define qué EMATP gestiona el préstamo
                .Map(dest => dest.ItemOrientationIds, src => src.Items.Select(i => i.OrientationId).ToList());
        }
    }
}
