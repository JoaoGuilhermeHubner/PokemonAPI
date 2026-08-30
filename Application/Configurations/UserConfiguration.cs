using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonTCGApi.Application.Models;

namespace PokemonTCGApi.Application.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(x => x.Id);
           //////////////////////////////////////
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);
           /////////////////////////////////////
            builder.Property(x => x.LastName)
                .IsRequired()
                .HasMaxLength(100);
           ////////////////////////////////////
            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(100);
            builder.HasIndex(x => x.Email)
                .IsUnique();
            /////////////////////////////////
            builder.Property(x => x.Username)
                .IsRequired()
                .HasMaxLength(50);
            builder.HasIndex(x => x.Username)
                .IsUnique();
            ////////////////////////////////
            builder.HasMany(x => x.Collections)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
