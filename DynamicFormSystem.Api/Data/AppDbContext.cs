using DynamicFormSystem.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace DynamicFormSystem.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<FormDefinition> FormDefinitions => Set<FormDefinition>();
    public DbSet<FormField> FormFields => Set<FormField>();
    public DbSet<FieldOption> FieldOptions => Set<FieldOption>();
    public DbSet<FieldValidationRule> FieldValidationRules => Set<FieldValidationRule>();
    public DbSet<User> Users => Set<User>();
    public DbSet<FormSubmission> FormSubmissions => Set<FormSubmission>();
    public DbSet<FormSubmissionValue> FormSubmissionValues => Set<FormSubmissionValue>();

    private static readonly DateTime SeedTimestamp = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FormDefinition>(e =>
        {
            e.ToTable("FormDefinitions");
            e.Property(x => x.FormKey).HasMaxLength(100).IsRequired();
            e.Property(x => x.SectionTitle).HasMaxLength(200).IsRequired();
            e.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            e.Property(x => x.UpdatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            e.Property(x => x.IsActive).HasDefaultValue(true);
            e.Property(x => x.Version).HasDefaultValue(1);
            e.HasIndex(x => new { x.FormKey, x.Version })
                .IsUnique()
                .HasDatabaseName("UQ_FormDefinitions_Key_Version");

            e.HasData(new FormDefinition
            {
                Id = 1,
                FormKey = "claim-details-v1",
                Version = 1,
                SectionTitle = "CLAIM DETAILS",
                IsActive = true,
                CreatedAt = SeedTimestamp,
                UpdatedAt = SeedTimestamp
            });
        });

        modelBuilder.Entity<FormField>(e =>
        {
            e.ToTable("FormFields");
            e.Property(x => x.FieldKey).HasMaxLength(100).IsRequired();
            e.Property(x => x.Label).HasMaxLength(200).IsRequired();
            e.Property(x => x.InputType).HasMaxLength(30).IsRequired();
            e.Property(x => x.DefaultValue).HasMaxLength(500);
            e.Property(x => x.Placeholder).HasMaxLength(200);
            e.Property(x => x.OptionsSource).HasMaxLength(100);
            e.Property(x => x.ColumnSpan).HasDefaultValue(1);
            e.Property(x => x.IsRequired).HasDefaultValue(false);
            e.Property(x => x.IsActive).HasDefaultValue(true);

            e.HasIndex(x => new { x.FormDefinitionId, x.FieldKey })
                .IsUnique()
                .HasDatabaseName("UQ_FormFields_Form_Key");
            e.HasIndex(x => new { x.FormDefinitionId, x.DisplayOrder })
                .HasDatabaseName("IX_FormFields_Form_Order");

            e.HasOne(x => x.FormDefinition)
                .WithMany(x => x.Fields)
                .HasForeignKey(x => x.FormDefinitionId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasData(
                new FormField { Id = 1, FormDefinitionId = 1, FieldKey = "imageNo", Label = "Image No", InputType = "text", DisplayOrder = 1, IsRequired = true, ColumnSpan = 1 },
                new FormField { Id = 2, FormDefinitionId = 1, FieldKey = "taxId", Label = "Tax ID", InputType = "text", DisplayOrder = 2, IsRequired = true, Placeholder = "Enter Tax ID", ColumnSpan = 1 },
                new FormField { Id = 3, FormDefinitionId = 1, FieldKey = "providerType", Label = "Provider Type", InputType = "dropdown", DisplayOrder = 3, IsRequired = true, ColumnSpan = 1 },
                new FormField { Id = 4, FormDefinitionId = 1, FieldKey = "state", Label = "State", InputType = "dropdown", DisplayOrder = 4, IsRequired = false, DefaultValue = "Karnataka", ColumnSpan = 1 },
                new FormField { Id = 5, FormDefinitionId = 1, FieldKey = "remarks", Label = "Remarks", InputType = "textarea", DisplayOrder = 5, IsRequired = false, Placeholder = "Optional notes…", ColumnSpan = 2 },
                new FormField { Id = 6, FormDefinitionId = 1, FieldKey = "outcome", Label = "Outcome", InputType = "dropdown", DisplayOrder = 6, IsRequired = true, DefaultValue = "Complete", ColumnSpan = 1 },
                new FormField { Id = 7, FormDefinitionId = 1, FieldKey = "assignedTo", Label = "Assigned To", InputType = "dropdown", DisplayOrder = 7, IsRequired = false, Placeholder = "Select user", OptionsSource = "users", ColumnSpan = 1 }
            );
        });

        modelBuilder.Entity<FieldOption>(e =>
        {
            e.ToTable("FieldOptions");
            e.Property(x => x.OptionValue).HasMaxLength(200).IsRequired();
            e.Property(x => x.OptionLabel).HasMaxLength(200);
            e.Property(x => x.DisplayOrder).HasDefaultValue(0);

            e.HasIndex(x => new { x.FormFieldId, x.DisplayOrder })
                .HasDatabaseName("IX_FieldOptions_Field_Order");

            e.HasOne(x => x.FormField)
                .WithMany(x => x.Options)
                .HasForeignKey(x => x.FormFieldId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasData(
                // providerType (FormFieldId = 3)
                new FieldOption { Id = 1, FormFieldId = 3, OptionValue = "Non PAR", DisplayOrder = 1 },
                new FieldOption { Id = 2, FormFieldId = 3, OptionValue = "PAR", DisplayOrder = 2 },
                // state (FormFieldId = 4)
                new FieldOption { Id = 3, FormFieldId = 4, OptionValue = "Karnataka", DisplayOrder = 1 },
                new FieldOption { Id = 4, FormFieldId = 4, OptionValue = "Maharashtra", DisplayOrder = 2 },
                new FieldOption { Id = 5, FormFieldId = 4, OptionValue = "Tamil Nadu", DisplayOrder = 3 },
                // outcome (FormFieldId = 6)
                new FieldOption { Id = 6, FormFieldId = 6, OptionValue = "Complete", DisplayOrder = 1 },
                new FieldOption { Id = 7, FormFieldId = 6, OptionValue = "Pending", DisplayOrder = 2 },
                new FieldOption { Id = 8, FormFieldId = 6, OptionValue = "Rejected", DisplayOrder = 3 }
            );
        });

        modelBuilder.Entity<FieldValidationRule>(e =>
        {
            e.ToTable("FieldValidationRules");
            e.Property(x => x.RuleType).HasMaxLength(30).IsRequired();
            e.Property(x => x.RuleValue).HasMaxLength(500);
            e.Property(x => x.ErrorMessage).HasMaxLength(300);

            e.HasIndex(x => x.FormFieldId)
                .HasDatabaseName("IX_FieldValidationRules_Field");

            e.HasOne(x => x.FormField)
                .WithMany(x => x.ValidationRules)
                .HasForeignKey(x => x.FormFieldId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasData(
                new FieldValidationRule { Id = 1, FormFieldId = 1, RuleType = "maxLength", RuleValue = "30", ErrorMessage = "Image No must be 30 characters or fewer" },
                new FieldValidationRule { Id = 2, FormFieldId = 2, RuleType = "regex", RuleValue = "^[0-9]{9}$", ErrorMessage = "Tax ID must be exactly 9 digits" }
            );
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("Users");
            e.Property(x => x.Username).HasMaxLength(100).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(300).IsRequired();
            e.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            e.HasIndex(x => x.Username).IsUnique().HasDatabaseName("UQ_Users_Username");

            // Password for all seeded users: Admin@123  (dev/demo only — never reuse)
            const string devPasswordHash = "$2b$11$ksBV1j6JnUj3BgIKdrUKzO9LLchR4kPDv2gwtz3PZhdTYN0p8/R7q";

            e.HasData(
                new User { Id = 1, Username = "admin", PasswordHash = devPasswordHash, CreatedAt = SeedTimestamp },
                new User { Id = 2, Username = "jane.doe", PasswordHash = devPasswordHash, CreatedAt = SeedTimestamp },
                new User { Id = 3, Username = "john.smith", PasswordHash = devPasswordHash, CreatedAt = SeedTimestamp }
            );
        });

        modelBuilder.Entity<FormSubmission>(e =>
        {
            e.ToTable("FormSubmissions");
            e.Property(x => x.SubmittedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            e.HasOne(x => x.FormDefinition)
                .WithMany()
                .HasForeignKey(x => x.FormDefinitionId)
                .OnDelete(DeleteBehavior.NoAction);

            e.HasOne(x => x.SubmittedByUser)
                .WithMany()
                .HasForeignKey(x => x.SubmittedByUserId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<FormSubmissionValue>(e =>
        {
            e.ToTable("FormSubmissionValues");

            e.HasIndex(x => x.FormSubmissionId)
                .HasDatabaseName("IX_FormSubmissionValues_Submission");

            e.HasOne(x => x.FormSubmission)
                .WithMany(x => x.Values)
                .HasForeignKey(x => x.FormSubmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.FormField)
                .WithMany()
                .HasForeignKey(x => x.FormFieldId)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}