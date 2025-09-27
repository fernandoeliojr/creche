using Creche.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Creche.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Alunos> Alunos { get; set; } = default!;
    public DbSet<Atividades> Atividades { get; set; } = default!;
    public DbSet<Materiais> Materiais { get; set; } = default!;
    public DbSet<Profissionais> Profissionais { get; set; } = default!;
    public DbSet<Recados> Recados { get; set; } = default!;
    public DbSet<Turmas> Turmas { get; set; } = default!;



}
