using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SGE.Data;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan;

namespace SGE.Services
{
    /// <summary>
    /// Pone en fila las operaciones de préstamos que compiten por lo mismo: dos profesores que reservan
    /// netbooks a la vez, dos EMATP que entregan la misma netbook, o una reserva que se cancela mientras
    /// se entrega. Sin esto, las dos operaciones comprueban la disponibilidad al mismo tiempo, las dos
    /// ven lugar y las dos se guardan.
    /// <para>
    /// Se hace con bloqueos de fila de la base (<c>SELECT ... FOR UPDATE</c> dentro de una transacción):
    /// la segunda operación espera a que la primera termine y después ve lo que guardó. A diferencia de
    /// un semáforo en memoria, funciona aunque la aplicación corra en varios procesos, también frena a
    /// otras pantallas que cambian esas filas (por ejemplo, el estado de una netbook) y se libera sola al
    /// confirmar o descartar la transacción, aunque la operación falle.
    /// </para>
    /// <para>
    /// Para que no se trabe nunca (dos operaciones esperándose entre sí), siempre se bloquea en el mismo
    /// orden: primero los préstamos y después las netbooks u objetos.
    /// </para>
    /// </summary>
    internal static class LoanLocks
    {
        /// <summary>
        /// Abre la transacción. Con lectura confirmada (<see cref="IsolationLevel.ReadCommitted"/>) cada
        /// consulta ve lo último que se guardó, incluido lo que guardó la operación que se esperó.
        /// </summary>
        public static Task<IDbContextTransaction> BeginAsync(SGEDbContext context)
        {
            // El contexto dura lo que dura la conexión del usuario: si ya tenía cargado un préstamo, EF
            // devolvería esa copia (quizás vieja) en lugar de leerla de nuevo. Se sueltan las copias sin
            // cambios para que las comprobaciones (por ejemplo, que siga reservado) usen lo de la base.
            foreach (var entry in context.ChangeTracker.Entries()
                         .Where(e => e.Entity is Loan or LoanAsset && e.State == EntityState.Unchanged)
                         .ToList())
                entry.State = EntityState.Detached;

            return context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        }

        /// <summary>Bloquea los préstamos (para que no se entreguen, cancelen o devuelvan dos veces a la vez).</summary>
        public static Task LockLoansAsync(SGEDbContext context, IEnumerable<int> loanIds) =>
            LockRowsAsync<Loan>(context, nameof(Loan.Id), loanIds);

        /// <summary>
        /// Bloquea todas las netbooks. Las reservas de netbooks son por cantidad (no por netbook), así
        /// que cualquier operación de netbooks puede cambiar cuántas quedan libres.
        /// </summary>
        public static Task LockNetbooksAsync(SGEDbContext context)
        {
            var entity = context.Model.FindEntityType(typeof(Netbook))!;
            var table = entity.GetTableName();
            var key = entity.FindProperty(nameof(Netbook.Id))!.GetColumnName();
            var discriminator = entity.FindDiscriminatorProperty()!.GetColumnName();
            var sql = "SELECT `" + key + "` FROM `" + table + "` WHERE `" + discriminator + "` = {0} ORDER BY `" + key + "` FOR UPDATE";
            return context.Database.ExecuteSqlRawAsync(sql, Convert.ToInt32(entity.GetDiscriminatorValue()));
        }

        /// <summary>Bloquea los objetos elegidos (los objetos se reservan uno por uno).</summary>
        public static Task LockItemsAsync(SGEDbContext context, IEnumerable<int> itemIds) =>
            LockRowsAsync<Item>(context, nameof(Item.Id), itemIds);

        private static async Task LockRowsAsync<TEntity>(SGEDbContext context, string keyProperty, IEnumerable<int> ids)
        {
            // Siempre en el mismo orden (por Id) para que dos operaciones no se esperen entre sí
            var list = ids.Distinct().Order().ToList();
            if (list.Count == 0)
                return;

            var entity = context.Model.FindEntityType(typeof(TEntity))!;
            var table = entity.GetTableName();
            var key = entity.FindProperty(keyProperty)!.GetColumnName();
            var placeholders = string.Join(", ", list.Select((_, i) => "{" + i + "}"));
            var sql = "SELECT `" + key + "` FROM `" + table + "` WHERE `" + key + "` IN (" + placeholders + ") ORDER BY `" + key + "` FOR UPDATE";
            await context.Database.ExecuteSqlRawAsync(sql, list.Cast<object>());
        }
    }
}
