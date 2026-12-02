using AntDesign;
using SGE.Data.Enums;
using SGE.Data.ViewModels;

namespace SGE.Components.Pages.Modals.Loans
{
    /// <summary>Colores y textos comunes de las pantallas de préstamos.</summary>
    public static class LoanUi
    {
        public static TagColor StatusColor(LoanViewModel loan) =>
            loan.IsOverdue ? TagColor.Red
            : loan.IsExpired ? TagColor.Volcano
            : StatusColor(loan.Status);

        public static TagColor StatusColor(LoanStatus status) => status switch
        {
            LoanStatus.Pending => TagColor.Default,
            LoanStatus.Busy => TagColor.Gold,
            LoanStatus.Returned => TagColor.Green,
            _ => TagColor.Default
        };

        /// <summary>Color del punto en la línea de tiempo: verde completado, rojo problema, gris cerrado sin uso</summary>
        public static string EventColor(LoanEventViewModel e) => e.Type switch
        {
            LoanEventType.Completed => "green",
            LoanEventType.Returned => e.RequestId != null ? "red" : "green",
            LoanEventType.Swapped => "orange",
            LoanEventType.Cancelled or LoanEventType.NotPickedUp => "gray",
            _ => "gray"
        };

        public static string Time(TimeOnly time) => time.ToString("HH:mm");

        /// <summary>Qué se pidió: «20 netbooks» o los objetos</summary>
        public static string Summary(LoanViewModel loan) => loan.Type == TypeLoan.NetbookLoan
            ? $"{loan.Quantity ?? loan.DeliveredCount} netbooks"
            : string.Join(", ", loan.AssetNames);

        /// <summary>Devueltas: «8 de 10 devueltas» (solo si se entregó)</summary>
        public static string? ReturnProgress(LoanViewModel loan) =>
            loan.Status is LoanStatus.Busy or LoanStatus.Returned && loan.DeliveredCount > 0
                ? $"{loan.ReturnedCount} de {loan.DeliveredCount} devueltas"
                : null;
    }
}
