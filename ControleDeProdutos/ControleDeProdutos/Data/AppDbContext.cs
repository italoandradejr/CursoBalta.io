using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ControleDeProdutos.Models;

    public class AppDbContext : DbContext
    {
        public AppDbContext (DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<ControleDeProdutos.Models.ProdutoModel> ProdutoModel { get; set; } = default!;

public DbSet<ControleDeProdutos.Models.UsuarioModel> UsuarioModel { get; set; } = default!;

public DbSet<ControleDeProdutos.Models.LoginModel> LoginModel { get; set; } = default!;
    }
