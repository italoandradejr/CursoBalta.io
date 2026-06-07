using BlogEntity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlogEntity.Data.Mappings
{
    public class UserMap : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            //tabela
            builder.ToTable("User");

            //chave Primária
            builder.HasKey(c => c.Id);

            //Identity
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd()
                .UseIdentityColumn();

            //Propriedades
            builder.Property(x => x.Name)
                .IsRequired()
                .HasColumnName("Name")
                .HasColumnType("NVARCHAR")
                .HasMaxLength(100);

            builder.Property(x => x.Bio);
            builder.Property(x => x.Email);
            builder.Property(x => x.Image);
            builder.Property(x => x.PasswordHash);

            builder.Property(x => x.Slug)
               .IsRequired()
               .HasColumnName("Slug")
               .HasColumnType("VARCHAR")
               .HasMaxLength(100);


            //Indices
            builder
                .HasIndex(x => x.Slug, "IX_User_Slug")
                .IsUnique();



            builder.HasMany(c => c.Roles)
                   .WithMany(x => x.Users)
                   .UsingEntity<Dictionary<string, object>>( // entidade virtual
                       "UserRole",
                       role => role
                           .HasOne<Role>()
                           .WithMany()
                           .HasForeignKey("RoleId")
                           .HasConstraintName("FK_UserRole_RoleId")
                           .OnDelete(DeleteBehavior.Cascade),
                       user => user
                            .HasOne<User>()
                           .WithMany()
                           .HasForeignKey("UserId")
                           .HasConstraintName("FK_UserRole_UserId")
                           .OnDelete(DeleteBehavior.Cascade));
        }
    }
}
