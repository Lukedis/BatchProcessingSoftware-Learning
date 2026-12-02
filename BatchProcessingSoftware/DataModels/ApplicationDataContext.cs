using System;
using System.IO;
using Microsoft.EntityFrameworkCore;

namespace BatchProcessingSoftware.DataModels;

public class ApplicationDataContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        Directory.CreateDirectory(StoragePath);

        optionsBuilder.UseSqlite($"Data Source={DatabasePath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 配置TPC策略
        modelBuilder.Entity<ActionDataModel>()
            .UseTpcMappingStrategy()
            .HasKey(model => model.Id);

        // PrintSettings 1 : N Profiles
        modelBuilder.Entity<PrintSettingsProfileDataModel>()
            .HasOne(profile => profile.PrintSettings)
            .WithMany(printSettings => printSettings.Profiles)
            .HasForeignKey(profile => profile.PrintSettingsId)
            .OnDelete(DeleteBehavior.Cascade);

        // PrintSettings 1 : N PrintJobs
        modelBuilder.Entity<PrintJobDataModel>()
            .HasOne(printJob => printJob.PrintSettings)
            .WithMany(printSettings => printSettings.PrintJobs)
            .HasForeignKey(printJob => printJob.PrintSettingsId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProcessDataModel>()
            .HasKey(model => model.Id);

        modelBuilder.Entity<ProcessDataModel>()
            .HasMany(process => process.Actions)
            .WithOne(processAction => processAction.Process)
            .HasForeignKey(processAction => processAction.ProcessId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    #region Pages

    public DbSet<SettingsDataModel> Settings { get; set; }

    public DbSet<ProcessDataModel> Processes { get; set; }

    #endregion

    #region Actions

    public DbSet<PrintJobDataModel> PrintJobs { get; set; }

    public DbSet<PrintSettingsDataModel> PrintSettings { get; set; }

    public DbSet<PrintSettingsProfileDataModel> PrintSettingsProfiles { get; set; }

    public DbSet<CustomPropertiesDataModel> CustomProperties { get; set; }

    public DbSet<FileInfoDataModel> FileInfos { get; set; }

    public DbSet<SaveModelDataModel> SaveModels { get; set; }

    public DbSet<SaveDrawingDataModel> SaveDrawings { get; set; }

    public DbSet<ImportFileDataModel> ImportFiles { get; set; }

    public DbSet<DrawingTemplateDataModel> DrawingTemplates { get; set; }

    public DbSet<MacrosDataModel> Macros { get; set; }

    #endregion

    #region Database path

    private static readonly string StoragePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BatchProcessingSoftware");

    private static readonly string DatabasePath =
        Path.Combine(StoragePath, "BatchProcessingSoftware.db");

    #endregion
}