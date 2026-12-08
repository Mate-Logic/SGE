using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SGE.Data.Models.Identity;
using SGE.Data.Enums;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.Models.People.PeopleAssets;
using SGE.Data.Models.Personal;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Request;
using SGE.Data.Models.PhysicalObjects.PhysicalAssets.Loan;
using SGE.Data.Models.SchoolArea;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SGE.Data.Models;
using SGE.Data.Models.Categories;
using SGE.Data.Models.Images;
using SGE.Data.Models.People;
using SGE.Data.Models.SchoolArea.Assets;

namespace SGE.Data
{
    public class SGEDbContext : IdentityDbContext<ApplicationUser>
    {
        // Tablas (Entidades)
        public DbSet<Computer> Computers { get; set; }
        public DbSet<ComputerMonitor> ComputerMonitors { get; set; }
        public DbSet<Person> People { get; set; }
        public DbSet<StudentResponsible> StudentResponsibles { get; set; }
        public DbSet<Area> Areas { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<AbstractImage> Images { get; set; }

        // Tablas (Reportes / Planillas)
        public DbSet<Loan> Loans { get; set; }
        public DbSet<LoanAsset> LoanAssets { get; set; }
        public DbSet<LoanEvent> LoanEvents { get; set; }
        public DbSet<RequestEMATP> ComputerRequests { get; set; }

        // Tablas Asistencia
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<AttendanceRecord> AttendanceRecords { get; set; }

        // Tabla de Categorias
        public DbSet<Category> Categories { get; set; }

        // Tablas relacionado con lo de Reservas
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<AvailableSchedule> AvailableSchedules { get; set; }
        public DbSet<ReservableArea> ReservableAreas { get; set; }

        // Plantas del plano del edificio
        public DbSet<Floor> Floors { get; set; }

        // Orientaciones de la escuela (se cargan desde Administración)
        public DbSet<Orientation> Orientations { get; set; }

        // Años, divisiones y asignaciones de preceptoría
        public DbSet<SchoolYear> SchoolYears { get; set; }
        public DbSet<Division> Divisions { get; set; }
        public DbSet<DivisionPreceptorAssignment> DivisionPreceptorAssignments { get; set; }

        public DbSet<SchoolSettings> SchoolSettings { get; set; }

        public SGEDbContext(DbContextOptions<SGEDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Tablas de ASP.NET Core Identity (usuarios, roles, etc.)
            base.OnModelCreating(modelBuilder);

            // Orientaciones: nombre único; no se pueden borrar mientras haya salones, estudiantes, EMATP o ítems que las usen
            modelBuilder.Entity<Orientation>()
                .HasIndex(o => o.Name)
                .IsUnique();

            modelBuilder.Entity<SchoolYear>()
                .HasIndex(y => y.Number)
                .IsUnique();

            modelBuilder.Entity<Division>()
                .HasIndex(d => new { d.SchoolYearId, d.Name })
                .IsUnique();

            modelBuilder.Entity<Division>()
                .HasOne(d => d.SchoolYear)
                .WithMany(y => y.Divisions)
                .HasForeignKey(d => d.SchoolYearId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Division>()
                .HasOne(d => d.Area)
                .WithMany()
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Division>()
                .Property(d => d.Shift)
                .HasConversion<string>()
                .HasMaxLength(255);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.SchoolYear)
                .WithMany(y => y.Students)
                .HasForeignKey(s => s.SchoolYearId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Division)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.DivisionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DivisionPreceptorAssignment>(assignment =>
            {
                assignment.HasOne(a => a.Division)
                    .WithMany(d => d.PreceptorAssignments)
                    .HasForeignKey(a => a.DivisionId)
                    .OnDelete(DeleteBehavior.Restrict);
                assignment.HasOne(a => a.Preceptor)
                    .WithMany()
                    .HasForeignKey(a => a.PreceptorId)
                    .OnDelete(DeleteBehavior.Restrict);
                assignment.Property(a => a.Role).HasConversion<int>();
                assignment.HasIndex(a => new { a.DivisionId, a.Role, a.StartDate });
                assignment.HasIndex(a => a.PreceptorId);
            });

            // Plano: nombre de planta único; al borrar una planta sus salones quedan sin ubicar
            modelBuilder.Entity<Floor>()
                .HasIndex(f => f.Name)
                .IsUnique();

            modelBuilder.Entity<Area>()
                .HasOne(a => a.Floor)
                .WithMany(f => f.Areas)
                .HasForeignKey(a => a.FloorId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Area>()
                .HasOne(a => a.Orientation)
                .WithMany()
                .HasForeignKey(a => a.OrientationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Student y EMATP tienen OrientationId en la misma tabla (People): cada uno con su columna
            modelBuilder.Entity<Student>()
                .Property(s => s.OrientationId)
                .HasColumnName("OrientationId");

            modelBuilder.Entity<EMATP>()
                .Property(e => e.OrientationId)
                .HasColumnName("EmatpOrientationId");

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Orientation)
                .WithMany()
                .HasForeignKey(s => s.OrientationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Responsables: un estudiante puede tener varios y un responsable varios estudiantes a cargo.
            // El vínculo tiene datos propios (nivel y parentesco), así que se mapea como entidad.
            modelBuilder.Entity<StudentResponsible>(link =>
            {
                link.ToTable("StudentResponsibles");
                link.HasKey(l => new { l.StudentId, l.ResponsibleId });
                link.HasOne(l => l.Student).WithMany(s => s.ResponsibleLinks).HasForeignKey(l => l.StudentId);
                link.HasOne(l => l.Responsible).WithMany(r => r.StudentLinks).HasForeignKey(l => l.ResponsibleId);
                link.Property(l => l.Level).HasConversion<int>();
                link.Property(l => l.Relationship).HasConversion<int>();
            });

            modelBuilder.Entity<EMATP>()
                .HasOne(e => e.Orientation)
                .WithMany()
                .HasForeignKey(e => e.OrientationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Solicitud de correo educativo → persona que la pidió
            modelBuilder.Entity<EducationalEmailRequest>()
                .HasOne(r => r.Requester)
                .WithMany()
                .HasForeignKey(r => r.RequesterId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Item>()
                .HasOne(i => i.Orientation)
                .WithMany()
                .HasForeignKey(i => i.OrientationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación uno a uno: Area -> ReservableArea (opcional)
            modelBuilder.Entity<Area>()
                .HasOne(a => a.ReservableInfo)
                .WithOne()
                .HasForeignKey<ReservableArea>(r => r.Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación uno a muchos: ReservableArea -> AvailableSchedule
            modelBuilder.Entity<ReservableArea>()
                .HasMany(r => r.AvailableSchedules)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);

            // Relación uno a muchos: ReservableArea -> Reservation
            modelBuilder.Entity<ReservableArea>()
                .HasMany(r => r.Reservations)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);

            //Foreaneas 1:1
            modelBuilder.Entity<Person>()
                .HasOne(p => p.ProfileImage)
                .WithOne(pi => pi.Person)
                .HasForeignKey<ProfileImage_Person>(pi => pi.PersonId); // Clave foránea en ProfileImage

            modelBuilder.Entity<Area>()
                .HasOne(a => a.ImageArea)
                .WithOne(ai => ai.Area)
                .HasForeignKey<AreaImage_Area>(ai => ai.AreaId); // Clave foránea en AreaImage

            modelBuilder.Entity<Item>()
                .HasOne(i => i.ItemImage)
                .WithOne(ii => ii.Item)
                .HasForeignKey<ItemImage_Item>(ii => ii.ItemId); // Clave foránea en ItemImage

            // Foraneas 1:n
            modelBuilder.Entity<Desktop>()
                .HasOne(d => d.Location)
                .WithMany() // No agregamos una colección en Area
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.SetNull);

            // Préstamos: netbooks u objetos prestados (LoanAsset) y su historial (LoanEvent)

            modelBuilder.Entity<LoanAsset>(asset =>
            {
                asset.HasOne(a => a.Loan).WithMany(l => l.Assets).HasForeignKey(a => a.LoanId).OnDelete(DeleteBehavior.Cascade);
                asset.HasOne(a => a.Netbook).WithMany(n => n.LoanAssets).HasForeignKey(a => a.NetbookId).OnDelete(DeleteBehavior.Restrict);
                asset.HasOne(a => a.Item).WithMany(i => i.LoanAssets).HasForeignKey(a => a.ItemId).OnDelete(DeleteBehavior.Restrict);
                asset.HasOne(a => a.Request).WithMany().HasForeignKey(a => a.RequestId).OnDelete(DeleteBehavior.SetNull);
                asset.Property(a => a.ReturnReason).HasConversion<int>();
                // Para saber rápido qué está afuera
                asset.HasIndex(a => new { a.NetbookId, a.ReturnedAt });
                asset.HasIndex(a => new { a.ItemId, a.ReturnedAt });
            });

            modelBuilder.Entity<LoanEvent>(loanEvent =>
            {
                loanEvent.HasOne(e => e.Loan).WithMany(l => l.Events).HasForeignKey(e => e.LoanId).OnDelete(DeleteBehavior.Cascade);
                loanEvent.HasOne(e => e.Request).WithMany().HasForeignKey(e => e.RequestId).OnDelete(DeleteBehavior.SetNull);
                loanEvent.Property(e => e.Type).HasConversion<int>();
            });

            // Para buscar los préstamos de un día
            modelBuilder.Entity<Loan>().HasIndex(l => new { l.RequiredDate, l.Status });

            // Enums

            modelBuilder
            .Entity<ComputerMonitor>()
                .Property(cm => cm.Resolution)
                .HasConversion<string>()
                .HasMaxLength(255);

            modelBuilder
            .Entity<ComputerMonitor>()
                .Property(cm => cm.AspectRatio)
                .HasConversion<string>()
                .HasMaxLength(255);

            modelBuilder
            .Entity<ComputerMonitor>()
                .Property(cm => cm.ConnectionTypes)
                .HasConversion<string>()
                .HasMaxLength(255);

            modelBuilder
            .Entity<AttendanceRecord>()
                .Property(a => a.Type)
                .HasConversion<string>()
                .HasMaxLength(255);

            modelBuilder
            .Entity<Computer>()
                .Property(o => o.typeStorage)
                .HasConversion<string>()
                .HasMaxLength(255);

            modelBuilder
            .Entity<Person>()
                .Property(p => p.Gender)
                .HasConversion<string>()
                .HasMaxLength(255);

            modelBuilder
            .Entity<Professor>()
                .Property(p => p.EducationLevel)
                .HasConversion<string>()
                .HasMaxLength(255);

            modelBuilder
            .Entity<Area>()
                .Property(a => a.AreaType)
                .HasConversion<string>()
                .HasMaxLength(255);

            modelBuilder
            .Entity<Loan>()
                .Property(o => o.Status)
                .HasConversion<int>()
                .HasMaxLength(255);

            //Enums Discriminadores

            modelBuilder.Entity<Person>()
                .Property(p => p.TypePerson)
                .HasConversion<int>();

            modelBuilder.Entity<Computer>()
                .Property(c => c.Type)
                .HasConversion<int>();

            modelBuilder.Entity<RequestEMATP>()
                .Property(s => s.Type)
                .HasConversion<int>();

            modelBuilder.Entity<Loan>()
                .Property(l => l.Type)
                .HasConversion<int>();

            modelBuilder.Entity<Category>()
                .Property(c => c.Type)
                .HasConversion<int>();

            modelBuilder.Entity<Item>()
                .Property(i => i.Type)
                .HasConversion<int>();

            modelBuilder.Entity<AbstractImage>()
                .Property(a => a.ImageType)
                .HasConversion<int>();

            // Unique

            modelBuilder.Entity<Computer>()
                .HasIndex(o => o.DeviceName)
                .IsUnique();

            modelBuilder.Entity<Item>()
                .HasIndex(i => i.Code)
                .IsUnique();

            // Discriminadores

            modelBuilder.Entity<Person>()
                .HasDiscriminator(p => p.TypePerson)
                .HasValue<SchoolPrincipal>(TypePerson.SchoolDirector)
                .HasValue<EMATP>(TypePerson.EMATP)
                .HasValue<Professor>(TypePerson.Teacher)
                .HasValue<Student>(TypePerson.Student)
                .HasValue<SchoolEmployee>(TypePerson.SchoolEmployee)
                .HasValue<Preceptor>(TypePerson.Preceptor)
                .HasValue<Secretary>(TypePerson.Secretary)
                .HasValue<Responsible>(TypePerson.Responsible);

            modelBuilder
                .Entity<Computer>()
                .HasDiscriminator(c => c.Type)
                .HasValue<Desktop>(TypeComputer.Computer)
                .HasValue<Netbook>(TypeComputer.Netbook);

            modelBuilder
                .Entity<RequestEMATP>()
                .HasDiscriminator(s => s.Type)
                .HasValue<InstallationRequest>(TypeRequest.ProgramInstallation)
                .HasValue<FailureRequest>(TypeRequest.FailureReport)
                .HasValue<EducationalEmailRequest>(TypeRequest.EducationalEmailRequest);

            modelBuilder
                .Entity<Loan>()
                .HasDiscriminator(l => l.Type)
                .HasValue<NetbookLoan>(TypeLoan.NetbookLoan)
                .HasValue<ItemLoan>(TypeLoan.ItemLoan);

            modelBuilder
                .Entity<Category>()
                .HasDiscriminator(c => c.Type)
                .HasValue<AreaCategory>(TypeCategory.AreaCategory)
                .HasValue<ItemCategory>(TypeCategory.ItemCategory);

            modelBuilder
                .Entity<Item>()
                .HasDiscriminator(i => i.Type)
                .HasValue<ReturnableItem>(TypeItem.ReturnableItem)
                .HasValue<ConsumableItem>(TypeItem.ConsumableItem);

            modelBuilder
                .Entity<AbstractImage>()
                .HasDiscriminator(ai => ai.ImageType)
                .HasValue<AreaImage_Area>(TypeImage.AreaImage)
                .HasValue<ItemImage_Item>(TypeImage.ItemImage)
                .HasValue<ProfileImage_Person>(TypeImage.ProfileImage);
        }
    }
}
