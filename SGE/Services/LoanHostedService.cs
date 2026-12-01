using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SGE.Data;
using SGE.Data.Enums;
using SGE.Data.Models.PhysicalObjects;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SGE.Services
{
    public class LoanHostedService : IHostedService, IDisposable
    {
        private Timer? _timer;
        private readonly IServiceProvider _serviceProvider;

        public LoanHostedService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            // Configurar el temporizador para ejecutar CheckLoans cada 24 horas
            _timer = new Timer(CheckLoans, null, TimeSpan.Zero, TimeSpan.FromDays(1));
            return Task.CompletedTask;
        }

        private void CheckLoans(object? state)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<SGEDbContext>();

                    // Obtener la fecha actual
                    var currentDate = DateOnly.FromDateTime(DateTime.Now);
                    var twoWeeksAgo = currentDate.AddDays(-14);

                    // Todo se hace con actualizaciones y borrados masivos en la base, sin traer los
                    // préstamos a memoria (antes había una consulta extra por cada préstamo de netbooks)
                    using var transaction = dbContext.Database.BeginTransaction();

                    // Préstamos de hoy: en uso
                    dbContext.Loans
                        .Where(l => l.RequiredDate == currentDate)
                        .ExecuteUpdate(s => s.SetProperty(l => l.Status, LoanStatus.Busy));

                    // Netbooks prestadas hoy: no disponibles
                    dbContext.Computers.OfType<Netbook>()
                        .Where(n => n.Loans!.Any(l => l.RequiredDate == currentDate))
                        .ExecuteUpdate(s => s.SetProperty(n => n.IsAvailable, false));

                    // Eliminar préstamos con RequiredDate hace más de 2 semanas
                    dbContext.Loans
                        .Where(l => l.RequiredDate < twoWeeksAgo)
                        .ExecuteDelete();

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("Error al procesar préstamos.", ex);
                }
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}
