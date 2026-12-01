using Microsoft.EntityFrameworkCore;
using SaberOnline.Models;

namespace SaberOnline.Data
{
    public class SaberOnlineContext : DbContext
    {
        public SaberOnlineContext(DbContextOptions<SaberOnlineContext> options) : base(options)
        {
        }

        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Matricula> Matriculas { get; set; }
        public DbSet<Certificado> Certificados { get; set; }
        public DbSet<Avaliacao> Avaliacoes { get; set; }
        public DbSet<ListaEspera> ListasEspera { get; set; }
        public DbSet<Notificacao> Notificacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Certificado)
                .WithOne(c => c.Matricula)
                .HasForeignKey<Certificado>(c => c.MatriculaId);

            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Avaliacao)
                .WithOne(a => a.Matricula)
                .HasForeignKey<Avaliacao>(a => a.MatriculaId);

            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Aluno)
                .WithMany(a => a.Matriculas)
                .HasForeignKey(m => m.AlunoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Curso)
                .WithMany(c => c.Matriculas)
                .HasForeignKey(m => m.CursoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Curso>().HasData(
                new Curso { Id = 1, Nome = "Java Back-End", Area = "Tecnologia", Nivel = "Iniciante", CargaHoraria = 60, Vagas = 20, Preco = 250.00, NotaMedia = 0 },
                new Curso { Id = 2, Nome = "Banco de Dados", Area = "Tecnologia", Nivel = "Intermediario", CargaHoraria = 40, Vagas = 25, Preco = 180.00, NotaMedia = 0 },
                new Curso { Id = 3, Nome = "Gestao de Projetos", Area = "Gestao", Nivel = "Iniciante", CargaHoraria = 30, Vagas = 0, Preco = 150.00, NotaMedia = 0 }
            );

            modelBuilder.Entity<Aluno>().HasData(
                new Aluno { Id = 1, Nome = "Ana Souza", Email = "ana@email.com", Telefone = "(21) 99999-0001", DataNascimento = new DateTime(2000, 3, 15), Situacao = "Ativo" },
                new Aluno { Id = 2, Nome = "Bruno Lima", Email = "bruno@email.com", Telefone = "(21) 99999-0002", DataNascimento = new DateTime(1998, 7, 22), Situacao = "Ativo" },
                new Aluno { Id = 3, Nome = "Carla Mendes", Email = "carla@email.com", Telefone = "(21) 99999-0003", DataNascimento = new DateTime(2001, 11, 5), Situacao = "Ativo" },
                new Aluno { Id = 4, Nome = "Diego Rocha", Email = "diego@email.com", Telefone = "(21) 99999-0004", DataNascimento = new DateTime(1995, 1, 30), Situacao = "Ativo" }
            );

            modelBuilder.Entity<Matricula>().HasData(
                new Matricula { Id = 1, AlunoId = 1, CursoId = 3, DataInicio = new DateTime(2026, 11, 2), Situacao = "Cursando", PercentualConclusao = 0, StatusPagamento = "PENDENTE", ValorPago = 0 }
            );
        }
    }
}
