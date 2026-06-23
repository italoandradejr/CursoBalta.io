// ==============================================================================
// SISTEMA INTEGRADO DE GESTÃO DE ATIVOS - RESUMO DAS 9 FASES
// Para rodar isso, crie um projeto "ASP.NET Core Empty" no Visual Studio,
// instale o pacote NuGet 'Microsoft.EntityFrameworkCore.InMemory' 
// e substitua o arquivo Program.cs por este código.
// ==============================================================================

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// --- FASE 5: CONFIGURAÇÃO INICIAL E INJEÇÃO DE DEPENDÊNCIA ---
var builder = WebApplication.CreateBuilder(args);

// --- FASE 4: O MUNDO DO BANCO DE DADOS (ENTITY FRAMEWORK CORE) ---
// Configurando um banco de dados em memória para testes (simulando um SQL Server)
builder.Services.AddDbContext<AppDbContext>(opcoes => 
    opcoes.UseInMemoryDatabase("BancoDeDadosAtivos"));

// --- FASE 6: ARQUITETURA E SEPARAÇÃO DE RESPONSABILIDADES ---
// Ensinando a Injeção de Dependência a entregar o Repositório quando solicitado
builder.Services.AddScoped<IAtivoRepository, AtivoRepository>();

var app = builder.Build();

// --- FASE 9: MIDDLEWARES (Interceptando requisições) ---
// Este código roda ANTES de qualquer requisição chegar na API
app.Use(async (context, next) =>
{
    Console.WriteLine($"[LOG] Nova requisição recebida: {context.Request.Method} {context.Request.Path}");
    await next.Invoke(); // Manda a requisição seguir em frente
    Console.WriteLine($"[LOG] Requisição finalizada com status: {context.Response.StatusCode}");
});

// ==============================================================================
// ROTAS DA API (FASE 5 e 9 - Minimal APIs)
// ==============================================================================

// ROTA 1: CADASTRAR UM NOVO ATIVO (Usa POST)
app.MapPost("/api/ativos", async (AtivoDto novoAtivoDto, IAtivoRepository repo) =>
{
    // --- FASE 1: TRATAMENTO DE ERROS (Try/Catch) ---
    try
    {
        // --- FASE 7: PATTERN MATCHING AVANÇADO ---
        // Validando se os dados do DTO (Record) estão corretos
        if (novoAtivoDto is { ValorAquisicao: <= 0 })
        {
            return Results.BadRequest("O valor do ativo deve ser maior que zero.");
        }

        // --- FASE 2: CLASSES E OBJETOS (Instanciando) ---
        var equipamento = new EquipamentoTI(novoAtivoDto.Nome, novoAtivoDto.ValorAquisicao);

        // Chamando o repositório para salvar no banco (Async/Await da Fase 5)
        await repo.AdicionarAsync(equipamento);

        return Results.Created($"/api/ativos/{equipamento.Id}", equipamento);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Erro ao salvar no banco: {ex.Message}");
    }
});

// ROTA 2: LISTAR E FILTRAR ATIVOS (Usa GET)
app.MapGet("/api/ativos/resumo", async (IAtivoRepository repo) =>
{
    var todosAtivos = await repo.ObterTodosAsync();

    // --- FASE 3: MANIPULAÇÃO DE DADOS EM MEMÓRIA (LINQ) ---
    // Filtrando com Where, projetando com Select e somando com Sum
    var ativosValidos = todosAtivos.Where(a => a.Ativo).ToList();
    decimal valorTotal = ativosValidos.Sum(a => a.ValorContabil);

    // --- FASE 9: FUNCS E DELEGATES ---
    // Uma função matemática armazenada em variável para calcular depreciação padrão (10%)
    Func<decimal, decimal> regraDepreciacao = valor => valor * 0.10m;

    // --- FASE 7: TUPLAS ---
    // Vamos criar uma lista de resultados contendo Múltiplos Valores (Nome, Depreciacao)
    var relatorio = ativosValidos.Select(a => 
    {
        decimal depreciacao = regraDepreciacao(a.ValorContabil);
        return (NomeAtivo: a.Nome, ValorDepreciacao: depreciacao); // Retornando a Tupla
    }).ToList();

    // Retorna um objeto anônimo formatado em JSON
    return Results.Ok(new 
    { 
        TotalAtivos = ativosValidos.Count, 
        PatrimonioTotal = valorTotal, 
        ProjecaoDepreciacao = relatorio 
    });
});

// Liga o servidor web!
app.Run();


// ==============================================================================
// DOMÍNIO, CLASSES E CONTRATOS (FASE 2 E 7)
// ==============================================================================

// --- FASE 2: INTERFACES (Contratos) ---
public interface IAtivo
{
    void Desativar();
}

// --- FASE 2: HERANÇA E ENCAPSULAMENTO ---
// Classe abstrata: Ninguém pode dar "new" nela diretamente, serve apenas de pai.
public abstract class AtivoBase : IAtivo
{
    public int Id { get; protected set; } // Protected: Apenas as filhas e o EF Core podem alterar o ID
    public string Nome { get; private set; } // Private Set: Protegendo o dado
    public decimal ValorContabil { get; private set; }
    public bool Ativo { get; private set; } = true; // FASE 1: Tipos de Dados (bool)

    // Construtor
    public AtivoBase(string nome, decimal valorContabil)
    {
        Nome = nome;
        ValorContabil = valorContabil;
    }

    public virtual void Desativar() // Virtual: Filhas podem reescrever esse comportamento
    {
        Ativo = false;
    }
}

// Classe Filha que herda de AtivoBase
public class EquipamentoTI : AtivoBase
{
    // O construtor da filha passa os dados para o construtor do pai (base)
    public EquipamentoTI(string nome, decimal valorContabil) : base(nome, valorContabil)
    {
    }

    // --- FASE 2: POLIMORFISMO (Override) ---
    public override void Desativar()
    {
        base.Desativar(); // Faz o que o pai faz (muda Ativo para false)
        // E adiciona uma regra nova específica para Equipamentos de TI
        Console.WriteLine($"[SISTEMA] Equipamento de TI '{Nome}' formatado e desativado com segurança.");
    }
}

// --- FASE 7: RECORDS E TIPOS ANULÁVEIS ---
// Record: Ideal para transportar dados do cliente para a API (Data Transfer Object - DTO)
// A string tem um '?' indicando que pode vir nula.
public record AtivoDto(string? Nome, decimal ValorAquisicao);


// ==============================================================================
// ACESSO A DADOS E ARQUITETURA (FASE 4 E 6)
// ==============================================================================

// O Banco de Dados (EF Core)
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Representa a tabela no banco
    public DbSet<EquipamentoTI> Equipamentos { get; set; }
}

// O Contrato do Repositório (FASE 6)
public interface IAtivoRepository
{
    Task AdicionarAsync(AtivoBase ativo);
    Task<List<AtivoBase>> ObterTodosAsync();
}

// A Implementação do Repositório (Quem fala com o EF Core)
public class AtivoRepository : IAtivoRepository
{
    private readonly AppDbContext _context;

    public AtivoRepository(AppDbContext context)
    {
        _context = context;
    }

    // --- FASE 5: PROGRAMAÇÃO ASSÍNCRONA (async/await/Task) ---
    public async Task AdicionarAsync(AtivoBase ativo)
    {
        if (ativo is EquipamentoTI eqp) // Pattern matching rápido
        {
            await _context.Equipamentos.AddAsync(eqp);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<AtivoBase>> ObterTodosAsync()
    {
        // O EF Core busca as linhas do banco e converte para objetos C# magicamente
        return await _context.Equipamentos.Cast<AtivoBase>().ToListAsync();
    }
}


// ==============================================================================
// TESTES AUTOMATIZADOS (FASE 8)
// *Nota: No mundo real, esta classe ficaria em um projeto separado (ex: SistemaAtivos.Tests)*
// ==============================================================================

/* 
using Xunit;

public class EquipamentoTITestes
{
    [Fact] // Indica que é um teste
    public void Desativar_QuandoChamado_DeveMudarStatusParaFalse()
    {
        // 1. ARRANGE (Preparar o cenário)
        var equipamento = new EquipamentoTI("Notebook Pro", 5000m);
        
        // 2. ACT (Agir - Executar a ação)
        equipamento.Desativar();
        
        // 3. ASSERT (Verificar se a lógica matemática/regra de negócio funcionou)
        Assert.False(equipamento.Ativo); 
    }
}
*/