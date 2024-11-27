using Microsoft.EntityFrameworkCore;

namespace OrdemProducao.Models;

public partial class AppDbContext : DbContext
{
    IConfiguration Configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<SmEpm> SmEpms { get; set; }

    public virtual DbSet<SmLote> SmLotes { get; set; }

    public virtual DbSet<SmNucleo> SmNucleos { get; set; }

    public virtual DbSet<SmOrdemproducao> SmOrdemproducaos { get; set; }

    public virtual DbSet<SmProduto> SmProdutos { get; set; }

    public virtual DbSet<SmTransformadore> SmTransformadores { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<SmEpm>(entity =>
        {
            entity.HasKey(e => e.SmEpmId).HasName("PRIMARY");

            entity.ToTable("sm_epm", tb => tb.HasComment("Tabela onde é armazenada as informações dos EPMs produzidos na filial de Taquara."));

            entity.Property(e => e.SmEpmId)
                .HasComment("Identificador unico para registro dos EPMs.")
                .HasColumnName("SM_EPM_Id");
            entity.Property(e => e.SmEpmCasModulo)
                .HasDefaultValueSql("'0'")
                .HasComment("Status que informa se o Casamento de Modulos foi feito, 1 para casamento de modulos realizado e 0 para casamento de modulos não realizado.")
                .HasColumnName("SM_EPM_CasModulo");
            entity.Property(e => e.SmEpmDataHora)
                .HasComment("Data e hora que foi produzido o EPM.")
                .HasColumnType("datetime")
                .HasColumnName("SM_EPM_DataHora");
            entity.Property(e => e.SmEpmDataHoraCm)
                .HasComment("Data e hora que foi realizado o Casamento de Modulos.")
                .HasColumnType("datetime")
                .HasColumnName("SM_EPM_DataHoraCM");
            entity.Property(e => e.SmEpmDataHoraIf)
                .HasComment("Data e hora que foi realizada a Inspeção Final.")
                .HasColumnType("datetime")
                .HasColumnName("SM_EPM_DataHoraIF");
            entity.Property(e => e.SmEpmEstacao)
                .HasDefaultValueSql("'0'")
                .HasComment("Número da estação onde foi produzido o EPM.")
                .HasColumnName("SM_EPM_Estacao");
            entity.Property(e => e.SmEpmInspFinalOk)
                .HasDefaultValueSql("'0'")
                .HasComment("Status que informa se a Inspeção Final foi feita, 1 para Inspeção Final realizada e 0 para Inspeção Final não realizada.")
                .HasColumnName("SM_EPM_InspFinalOk");
            entity.Property(e => e.SmEpmMatUsuario)
                .HasDefaultValueSql("'0'")
                .HasComment("Número da Matricula do usuario que produziu o EPM.")
                .HasColumnName("SM_EPM_MatUsuario");
            entity.Property(e => e.SmEpmMatUsuarioCm)
                .HasComment("Matricula do usuario que realizou o Casamento de Modulos.")
                .HasColumnName("SM_EPM_MatUsuarioCM");
            entity.Property(e => e.SmEpmMatUsuarioIf)
                .HasComment("Matricula do usuario que realizou a Inspeção Final.")
                .HasColumnName("SM_EPM_MatUsuarioIF");
            entity.Property(e => e.SmEpmNroSerie)
                .HasMaxLength(12)
                .HasDefaultValueSql("'0'")
                .HasComment("Número de Série SM único para os EPMs, sendo os primeiros 6 digitos o número da OP, próximos 5 digitos sequencial e o último digito verificador.")
                .HasColumnName("SM_EPM_NroSerie");
            entity.Property(e => e.SmEpmNroTrafo1)
                .HasMaxLength(25)
                .HasComment("Número de série SM do transformador onde será feito o casamento entre o EPM e transformador.")
                .HasColumnName("SM_EPM_NroTrafo1");
            entity.Property(e => e.SmEpmNroTrafo2)
                .HasMaxLength(25)
                .HasComment("Número de série SM do transformador onde será feito o casamento entre o EPM e transformador.")
                .HasColumnName("SM_EPM_NroTrafo2");
            entity.Property(e => e.SmEpmNroTrafo3)
                .HasMaxLength(25)
                .HasComment("Número de série SM do transformador onde será feito o casamento entre o EPM e transformador.")
                .HasColumnName("SM_EPM_NroTrafo3");
        });

        modelBuilder.Entity<SmLote>(entity =>
        {
            entity.HasKey(e => e.SmLtId).HasName("PRIMARY");

            entity.ToTable("sm_lotes", tb => tb.HasComment("Tabela onde é armazenada as informações dos Lotes produzidos na filial de Taquara."));

            entity.Property(e => e.SmLtId)
                .HasComment("Identificador unico para registro dos Lotes.")
                .HasColumnName("SM_LT_Id");
            entity.Property(e => e.SmLtDataHora)
                .HasComment("Data e hora que foi realizado o cadastro do Lote.")
                .HasColumnType("datetime")
                .HasColumnName("SM_LT_DataHora");
            entity.Property(e => e.SmLtLotePronto)
                .HasDefaultValueSql("'0'")
                .HasComment("Status para marcar o lote pronto, todos os produtos do lote precisam ter sido produzidos.")
                .HasColumnName("SM_LT_LotePronto");
            entity.Property(e => e.SmLtMatUsuario)
                .HasDefaultValueSql("'0'")
                .HasComment("Matricula do usuario que realizou o cadastro do Lote.")
                .HasColumnName("SM_LT_MatUsuario");
            entity.Property(e => e.SmLtNroLoteOdin)
                .HasDefaultValueSql("'0'")
                .HasComment("Número de Lote cadastrado no Odin para determinada Ordem de Produção.")
                .HasColumnName("SM_LT_NroLoteOdin");
            entity.Property(e => e.SmLtNroOp)
                .HasMaxLength(6)
                .HasComment("Numero da Ordem de Produção referente ao lote.")
                .HasColumnName("SM_LT_NroOP");
            entity.Property(e => e.SmLtNumero)
                .HasDefaultValueSql("'0'")
                .HasComment("Número sequencial para representar os lotes de alguma Ordem de Produção.")
                .HasColumnName("SM_LT_Numero");
            entity.Property(e => e.SmLtQuantidade)
                .HasDefaultValueSql("'0'")
                .HasComment("Quantidade de produtos do lote.")
                .HasColumnName("SM_LT_Quantidade");
        });

        modelBuilder.Entity<SmNucleo>(entity =>
        {
            entity.HasKey(e => e.SmNcId).HasName("PRIMARY");

            entity.ToTable("sm_nucleos", tb => tb.HasComment("Tabela onde é armazenada as informações dos Nucleos produzidos na filial de Taquara."));

            entity.Property(e => e.SmNcId)
                .HasComment("Identificador unico para registro dos Nucleos.")
                .HasColumnName("SM_NC_Id");
            entity.Property(e => e.SmNcDataHora)
                .HasComment("Data e hora que foi produzido o Nucleo.")
                .HasColumnType("datetime")
                .HasColumnName("SM_NC_DataHora");
            entity.Property(e => e.SmNcEstacao)
                .HasDefaultValueSql("'0'")
                .HasComment("Número da estação onde foi produzido o Nucleo.")
                .HasColumnName("SM_NC_Estacao");
            entity.Property(e => e.SmNcMatUsuario)
                .HasDefaultValueSql("'0'")
                .HasComment("Número da Matricula do usuario que produziu o Nucleo.")
                .HasColumnName("SM_NC_MatUsuario");
            entity.Property(e => e.SmNcNroSerie)
                .HasMaxLength(12)
                .HasComment("Número de Série SM único para os Nucleos, sendo os primeiros 6 digitos o número da OP, próximos 5 digitos sequencial e o último digito verificador.")
                .HasColumnName("SM_NC_NroSerie");
        });

        modelBuilder.Entity<SmOrdemproducao>(entity =>
        {
            entity.HasKey(e => e.SmOpId).HasName("PRIMARY");

            entity.ToTable("sm_ordemproducao", tb => tb.HasComment("Tabela onde são armazenadas as informações das Ordens de Produção, obtidas do sistema Odin referente à filial de Taquara."));

            entity.Property(e => e.SmOpId)
                .HasComment("Identificador unico para registro das OPs.")
                .HasColumnName("SM_OP_Id");
            entity.Property(e => e.SmOpAgenteEntrega).HasColumnName("SM_OP_AgenteEntrega");
            entity.Property(e => e.SmOpCaixasPorPallet)
                .HasDefaultValueSql("'0'")
                .HasComment("Quantidade de caixas por pallet referentes a OP.")
                .HasColumnName("SM_OP_CaixasPorPallet");
            entity.Property(e => e.SmOpCodMaterial)
                .HasMaxLength(25)
                .HasColumnName("SM_OP_CodMaterial");
            entity.Property(e => e.SmOpCodModelo)
                .HasMaxLength(9)
                .HasComment("Código de modelo de produtos da Star Measure.")
                .HasColumnName("SM_OP_CodModelo");
            entity.Property(e => e.SmOpData)
                .HasComment("Data do registro da Ordem de Produção no Sistema Odin.")
                .HasColumnName("SM_OP_Data");
            entity.Property(e => e.SmOpDataHoraOf)
                .HasColumnType("datetime")
                .HasColumnName("SM_OP_DataHoraOF");
            entity.Property(e => e.SmOpFrequencia)
                .HasDefaultValueSql("'0'")
                .HasColumnName("SM_OP_Frequencia");
            entity.Property(e => e.SmOpImpressao)
                .HasDefaultValueSql("'0'")
                .HasColumnName("SM_OP_Impressao");
            entity.Property(e => e.SmOpMarcaLaser).HasColumnName("SM_OP_MarcaLaser");
            entity.Property(e => e.SmOpMatUsuario)
                .HasDefaultValueSql("'0'")
                .HasComment("Número da Matricula do usuario que cadastrou a OP no SMP Taquara.")
                .HasColumnName("SM_OP_MatUsuario");
            entity.Property(e => e.SmOpNumero)
                .HasMaxLength(6)
                .HasComment("Número identificador das Ordens de Produção.")
                .HasColumnName("SM_OP_Numero");
            entity.Property(e => e.SmOpOpfinalizada)
                .HasDefaultValueSql("'0'")
                .HasComment("Status para marcar a OP finalizada, todos os lotes da OP precisam ter sido produzidos.")
                .HasColumnName("SM_OP_OPFinalizada");
            entity.Property(e => e.SmOpQtdPorCaixa)
                .HasDefaultValueSql("'0'")
                .HasComment("Quantidade de produtos por caixa referente a OP.")
                .HasColumnName("SM_OP_QtdPorCaixa");
            entity.Property(e => e.SmOpQuantidade)
                .HasDefaultValueSql("'0'")
                .HasComment("Quantidade de produtos a serem produzidos referente a OP.")
                .HasColumnName("SM_OP_Quantidade");
            entity.Property(e => e.SmOpTensaoAplicada)
                .HasDefaultValueSql("'0'")
                .HasComment("Valor da tensão aplicada no teste de cabo.")
                .HasColumnName("SM_OP_TensaoAplicada");
        });

        modelBuilder.Entity<SmProduto>(entity =>
        {
            entity.HasKey(e => e.SmPdId).HasName("PRIMARY");

            entity.ToTable("sm_produtos", tb => tb.HasComment("Tabela onde é armazenada as informações dos Cabos produzidos na filial de Taquara, o Cabo inicia como o Produto e será construído o produto final. "));

            entity.Property(e => e.SmPdId)
                .HasComment("Identificador unico para registro dos Cabos.")
                .HasColumnName("SM_PD_Id");
            entity.Property(e => e.SmPdCasModulo)
                .HasDefaultValueSql("'0'")
                .HasComment("Status que informa se o Casamento de Modulos foi feito, 1 para casamento de modulos realizado e 0 para casamento de modulos não realizado.")
                .HasColumnName("SM_PD_CasModulo");
            entity.Property(e => e.SmPdDataHoraCm)
                .HasComment("Data e hora que foi realizado o Casamento de Modulos.")
                .HasColumnType("datetime")
                .HasColumnName("SM_PD_DataHoraCM");
            entity.Property(e => e.SmPdDataHoraResina)
                .HasComment("Data e hora que foi realizado a Resinagem no produto.")
                .HasColumnType("datetime")
                .HasColumnName("SM_PD_DataHoraResina");
            entity.Property(e => e.SmPdImpressao)
                .HasDefaultValueSql("'0'")
                .HasColumnName("SM_PD_Impressao");
            entity.Property(e => e.SmPdMatUsuarioCm)
                .HasComment("Matricula do usuario que realizou o Casamento de Modulos.")
                .HasColumnName("SM_PD_MatUsuarioCM");
            entity.Property(e => e.SmPdMatUsuarioResina)
                .HasComment("Matricula do usuario que realizou a Resinagem no produto.")
                .HasColumnName("SM_PD_MatUsuarioResina");
            entity.Property(e => e.SmPdNroEpm)
                .HasMaxLength(25)
                .HasComment("Número de série SM do Nucleo onde será feito o casamento entre o Cabo e Nucleo.")
                .HasColumnName("SM_PD_NroEPM");
            entity.Property(e => e.SmPdNroLote)
                .HasDefaultValueSql("'0'")
                .HasComment("Número identificador de um Lote que o Cabo pertence.")
                .HasColumnName("SM_PD_NroLote");
            entity.Property(e => e.SmPdNroSerie)
                .HasMaxLength(12)
                .HasComment("Número de Série SM único para os Cabos, sendo os primeiros 6 digitos o número da OP, próximos 5 digitos sequencial e o último digito verificador.")
                .HasColumnName("SM_PD_NroSerie");
            entity.Property(e => e.SmPdStsResina)
                .HasDefaultValueSql("'0'")
                .HasComment("Status para marcar o progresso da etapa de Resinagem, 3 para produtos a serem resinados e 10 para produtos já resinados.")
                .HasColumnName("SM_PD_StsResina");
            entity.Property(e => e.SmPdStsTenAplicada)
                .HasDefaultValueSql("'0'")
                .HasComment("Status para marcar o progresso do teste de Tensão Aplicada, 3 para produtos a serem testados e 10 para produtos aprovados.")
                .HasColumnName("SM_PD_StsTenAplicada");
        });

        modelBuilder.Entity<SmTransformadore>(entity =>
        {
            entity.HasKey(e => e.SmTfId).HasName("PRIMARY");

            entity.ToTable("sm_transformadores", tb => tb.HasComment("Tabela onde é armazenada as informações dos transformadores produzidos na filial de Taquara."));

            entity.Property(e => e.SmTfId)
                .HasComment("Identificador unico para registro dos transformadores.")
                .HasColumnName("SM_TF_Id");
            entity.Property(e => e.SmTfCasModulo)
                .HasDefaultValueSql("'0'")
                .HasComment("Status que informa se o Casamento de Modulos foi feito, 1 para casamento de modulos realizado e 0 para casamento de modulos não realizado.")
                .HasColumnName("SM_TF_CasModulo");
            entity.Property(e => e.SmTfDataHora)
                .HasComment("Data e hora que foi produzido o transformador.")
                .HasColumnType("datetime")
                .HasColumnName("SM_TF_DataHora");
            entity.Property(e => e.SmTfDataHoraCm)
                .HasComment("Data e hora que foi realizado o Casamento de Modulos.")
                .HasColumnType("datetime")
                .HasColumnName("SM_TF_DataHoraCM");
            entity.Property(e => e.SmTfEstacao)
                .HasDefaultValueSql("'0'")
                .HasComment("Número da estação onde foi produzido o transformador.")
                .HasColumnName("SM_TF_Estacao");
            entity.Property(e => e.SmTfMatUsuario)
                .HasDefaultValueSql("'0'")
                .HasComment("Número da Matricula do usuario que produziu o transformador.")
                .HasColumnName("SM_TF_MatUsuario");
            entity.Property(e => e.SmTfMatUsuarioCm)
                .HasComment("Matricula do usuario que realizou o Casamento de Modulos.")
                .HasColumnName("SM_TF_MatUsuarioCM");
            entity.Property(e => e.SmTfNroNucleo)
                .HasMaxLength(25)
                .HasComment("Número de série SM do cabo onde será feito o casamento entre o transformador e cabo.")
                .HasColumnName("SM_TF_NroNucleo");
            entity.Property(e => e.SmTfNroSerie)
                .HasMaxLength(12)
                .HasDefaultValueSql("'0'")
                .HasComment("Número de Série SM único para os transformadores, sendo os primeiros 6 digitos o número da OP, próximos 5 digitos sequencial e o último digito verificador.")
                .HasColumnName("SM_TF_NroSerie");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    => optionsBuilder.UseMySql(Configuration.GetConnectionString("DefaultConnection"),
    ServerVersion.AutoDetect(Configuration.GetConnectionString("DefaultConnection")));

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}