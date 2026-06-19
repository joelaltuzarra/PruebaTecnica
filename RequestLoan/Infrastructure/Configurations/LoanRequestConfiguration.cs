using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnica.Domain;

namespace PruebaTecnica.Infrastructure.Configurations
{
    public class LoanRequestConfiguration : IEntityTypeConfiguration<LoanRequest>
    {
        public void Configure(EntityTypeBuilder<LoanRequest> builder)
        {
            builder.ToTable("LoanRequests");

            builder.HasKey(l => l.Id);
            builder.Property(l => l.Id).ValueGeneratedOnAdd();

            builder.Property(l => l.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(l => l.TermInMonths)
                .IsRequired();

            builder.Property(l => l.State)
                .IsRequired();

            builder.Property(l => l.UserId)
                .IsRequired();

            // Configurar la relación explícita hacia el usuario (Foreign Key)
            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}