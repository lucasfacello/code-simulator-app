using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.BusinessLogic.Key.Entities;
using CodeSimulator.BusinessLogic.LocalVariable.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Namespace.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeSimulator.Persistence;

public sealed class CodeSimulatorDbContext(DbContextOptions<CodeSimulatorDbContext> options)
    : DbContext(options)
{
    public DbSet<PrimitiveTypeEntity> PrimitiveTypeEntities { get; init; }
    public DbSet<ClassEntity> ClassEntities { get; init; }
    public DbSet<AttributeEntity> AttributeEntities { get; init; }
    public DbSet<MethodImplementationEntity> MethodImplementationEntities { get; init; }
    public DbSet<MethodAssociationEntity> MethodAssociations { get; init; }
    public DbSet<LocalVariableEntity> LocalVariableEntities { get; init; }
    public DbSet<ParameterEntity> ParameterEntities { get; init; }
    public DbSet<NamespaceEntity> NamespaceEntities { get; init; }
    public DbSet<InterfaceEntity> InterfaceEntities { get; init; }
    public DbSet<MethodSignatureEntity> MethodSignatureEntities { get; init; }
    public DbSet<KeyEntity> ApiKeysEntities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureSchema(modelBuilder);
        ConfigureSeedData(modelBuilder);
    }

    private static void ConfigureSchema(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AttributeEntity>(entity =>
        {
            entity.HasOne(a => a.DataType)
                .WithMany()
                .HasForeignKey(a => a.DataTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.ClassAssociated)
                .WithMany(c => c.Attributes)
                .HasForeignKey(a => a.ClassAssociatedId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MethodSignatureEntity>(entity =>
        {
            entity.HasOne(m => m.ReturnType)
                .WithMany()
                .HasForeignKey(m => m.ReturnTypeId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ms => ms.MethodImplementation)
                .WithOne(m => m.MethodSignature)
                .HasForeignKey<MethodImplementationEntity>(m => m.MethodSignatureId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MethodImplementationEntity>(entity =>
        {
            entity.HasOne(m => m.ClassAssociated)
                .WithMany(c => c.MethodImplementations)
                .HasForeignKey(m => m.ClassAssociatedId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LocalVariableEntity>(entity =>
        {
            entity.HasOne(lv => lv.DataType)
                .WithMany()
                .HasForeignKey(lv => lv.DataTypeId);

            entity.HasOne(lv => lv.MethodImplementationAssociated)
                .WithMany(m => m.LocalVariables)
                .HasForeignKey(lv => lv.MethodImplementationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ParameterEntity>(entity =>
        {
            entity.HasOne(p => p.DataType)
                .WithMany()
                .HasForeignKey(p => p.DataTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.MethodSignatureAssociated)
                .WithMany(m => m.Parameters)
                .HasForeignKey(p => p.MethodSignatureAssociatedId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MethodAssociationEntity>(entity =>
        {
            entity.HasKey(ma => ma.Id);

            entity.HasOne(ma => ma.ParentMethodImplementation)
                .WithMany(m => m.ChildAssociations)
                .HasForeignKey(ma => ma.ParentMethodImplementationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(ma => ma.ChildMethodImplementation)
                .WithMany(m => m.ParentAssociations)
                .HasForeignKey(ma => ma.ChildMethodImplementationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<NamespaceMemberEntity>()
            .UseTpcMappingStrategy();

        modelBuilder.Entity<NamespaceEntity>(entity =>
        {
            entity.HasMany(n => n.Children)
                .WithOne(nm => nm.BaseNamespace)
                .HasForeignKey(nm => nm.BaseNamespaceId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ClassEntity>(entity =>
        {
            entity.HasOne(c => c.BaseClass)
                .WithMany()
                .HasForeignKey(c => c.BaseClassId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ClassEntity>()
                .HasMany(c => c.InheritedInterfaces)
                .WithMany();
        });

        modelBuilder.Entity<NamespaceMemberEntity>(entity =>
        {
            entity.HasOne(nm => nm.BaseNamespace)
                .WithMany(n => n.Children)
                .HasForeignKey(nm => nm.BaseNamespaceId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InterfaceEntity>(entity =>
        {
            entity.HasMany(i => i.MethodSignatures)
                .WithOne(ms => ms.InterfaceAssociated)
                .HasForeignKey(ms => ms.InterfaceAssociatedId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureSeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NamespaceEntity>().HasData(
            PredefinedNamespaceEntities.System.ToSeedModel());

        modelBuilder.Entity<PrimitiveTypeEntity>().HasData(
            PredefinedPrimitiveTypeEntities.Bool,
            PredefinedPrimitiveTypeEntities.Byte,
            PredefinedPrimitiveTypeEntities.Sbyte,
            PredefinedPrimitiveTypeEntities.Char,
            PredefinedPrimitiveTypeEntities.Decimal,
            PredefinedPrimitiveTypeEntities.Double,
            PredefinedPrimitiveTypeEntities.Float,
            PredefinedPrimitiveTypeEntities.Int,
            PredefinedPrimitiveTypeEntities.Uint,
            PredefinedPrimitiveTypeEntities.Nint,
            PredefinedPrimitiveTypeEntities.Nuint,
            PredefinedPrimitiveTypeEntities.Long,
            PredefinedPrimitiveTypeEntities.Ulong,
            PredefinedPrimitiveTypeEntities.Short,
            PredefinedPrimitiveTypeEntities.UShort,
            PredefinedPrimitiveTypeEntities.Void);

        modelBuilder.Entity<ClassEntity>().HasData(
            PredefinedClassEntities.Object.ToSeedModel(),
            PredefinedClassEntities.String.ToSeedModel(),
            PredefinedClassEntities.Delegate.ToSeedModel(),
            PredefinedClassEntities.Dynamic.ToSeedModel(),
            PredefinedClassEntities.Type.ToSeedModel());

        modelBuilder.Entity<MethodSignatureEntity>().HasData(
            PredefinedMethodEntities.ObjectMethodSignaturesForSeed.Select(m => new
            {
                m.Id,
                m.Name,
                m.ReturnTypeId,
                m.MethodImplementationId
            }));

        modelBuilder.Entity<MethodImplementationEntity>().HasData(
            PredefinedMethodEntities.ObjectMethodsForSeed.Select(m => new
            {
                m.Id,
                m.MethodSignatureId,
                m.ClassAssociatedId,
                m.Access,
                m.InheritanceType,
                m.Scope
            }));

        modelBuilder.Entity<ParameterEntity>().HasData(
            PredefinedMethodEntities.ObjectMethodParametersForSeed);
    }
}
