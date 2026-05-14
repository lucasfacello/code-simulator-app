CREATE TABLE [dbo].[__EFMigrationsHistory] (
    [MigrationId]    NVARCHAR (150) NOT NULL,
    [ProductVersion] NVARCHAR (32)  NOT NULL,
    CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED ([MigrationId] ASC)
);


GO

CREATE TABLE [dbo].[ApiKeysEntities] (
    [ApiKey] NVARCHAR (450) NOT NULL,
    CONSTRAINT [PK_ApiKeysEntities] PRIMARY KEY CLUSTERED ([ApiKey] ASC)
);


GO

CREATE TABLE [dbo].[AttributeEntities] (
    [Id]                 UNIQUEIDENTIFIER NOT NULL,
    [Name]               NVARCHAR (MAX)   NOT NULL,
    [DataTypeId]         UNIQUEIDENTIFIER NOT NULL,
    [Access]             INT              NOT NULL,
    [ClassAssociatedId]  UNIQUEIDENTIFIER DEFAULT ('00000000-0000-0000-0000-000000000000') NOT NULL,
    [Scope]              INT              DEFAULT ((0)) NOT NULL,
    [InstantiatedTypeId] UNIQUEIDENTIFIER DEFAULT ('00000000-0000-0000-0000-000000000000') NOT NULL,
    CONSTRAINT [PK_AttributeEntities] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_AttributeEntities_ClassEntities_ClassAssociatedId] FOREIGN KEY ([ClassAssociatedId]) REFERENCES [dbo].[ClassEntities] ([Id]) ON DELETE CASCADE
);


GO

CREATE NONCLUSTERED INDEX [IX_AttributeEntities_ClassAssociatedId]
    ON [dbo].[AttributeEntities]([ClassAssociatedId] ASC);


GO

CREATE NONCLUSTERED INDEX [IX_AttributeEntities_DataTypeId]
    ON [dbo].[AttributeEntities]([DataTypeId] ASC);


GO

CREATE NONCLUSTERED INDEX [IX_AttributeEntities_InstantiatedTypeId]
    ON [dbo].[AttributeEntities]([InstantiatedTypeId] ASC);


GO

CREATE TABLE [dbo].[ClassEntities] (
    [Id]              UNIQUEIDENTIFIER NOT NULL,
    [Inheritance]     INT              NOT NULL,
    [BaseClassId]     UNIQUEIDENTIFIER NULL,
    [BaseNamespaceId] UNIQUEIDENTIFIER NULL,
    [Name]            NVARCHAR (MAX)   DEFAULT (N'') NOT NULL,
    CONSTRAINT [PK_ClassEntities] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ClassEntities_ClassEntities_BaseClassId] FOREIGN KEY ([BaseClassId]) REFERENCES [dbo].[ClassEntities] ([Id]),
    CONSTRAINT [FK_ClassEntities_NamespaceEntities_BaseNamespaceId] FOREIGN KEY ([BaseNamespaceId]) REFERENCES [dbo].[NamespaceEntities] ([Id])
);


GO

CREATE NONCLUSTERED INDEX [IX_ClassEntities_BaseClassId]
    ON [dbo].[ClassEntities]([BaseClassId] ASC);


GO

CREATE NONCLUSTERED INDEX [IX_ClassEntities_BaseNamespaceId]
    ON [dbo].[ClassEntities]([BaseNamespaceId] ASC);


GO

CREATE TABLE [dbo].[ClassEntityInterfaceEntity] (
    [ClassEntityId]         UNIQUEIDENTIFIER NOT NULL,
    [InheritedInterfacesId] UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_ClassEntityInterfaceEntity] PRIMARY KEY CLUSTERED ([ClassEntityId] ASC, [InheritedInterfacesId] ASC),
    CONSTRAINT [FK_ClassEntityInterfaceEntity_ClassEntities_ClassEntityId] FOREIGN KEY ([ClassEntityId]) REFERENCES [dbo].[ClassEntities] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ClassEntityInterfaceEntity_InterfaceEntities_InheritedInterfacesId] FOREIGN KEY ([InheritedInterfacesId]) REFERENCES [dbo].[InterfaceEntities] ([Id]) ON DELETE CASCADE
);


GO

CREATE NONCLUSTERED INDEX [IX_ClassEntityInterfaceEntity_InheritedInterfacesId]
    ON [dbo].[ClassEntityInterfaceEntity]([InheritedInterfacesId] ASC);


GO

CREATE TABLE [dbo].[InterfaceEntities] (
    [Id]              UNIQUEIDENTIFIER NOT NULL,
    [Name]            NVARCHAR (MAX)   NOT NULL,
    [BaseNamespaceId] UNIQUEIDENTIFIER NULL,
    CONSTRAINT [PK_InterfaceEntities] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_InterfaceEntities_NamespaceEntities_BaseNamespaceId] FOREIGN KEY ([BaseNamespaceId]) REFERENCES [dbo].[NamespaceEntities] ([Id])
);


GO

CREATE NONCLUSTERED INDEX [IX_InterfaceEntities_BaseNamespaceId]
    ON [dbo].[InterfaceEntities]([BaseNamespaceId] ASC);


GO

CREATE TABLE [dbo].[LocalVariableEntities] (
    [Id]                     UNIQUEIDENTIFIER NOT NULL,
    [Name]                   NVARCHAR (MAX)   NOT NULL,
    [DataTypeId]             UNIQUEIDENTIFIER NOT NULL,
    [MethodImplementationId] UNIQUEIDENTIFIER NOT NULL,
    [InstantiatedTypeId]     UNIQUEIDENTIFIER DEFAULT ('00000000-0000-0000-0000-000000000000') NOT NULL,
    CONSTRAINT [PK_LocalVariableEntities] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_LocalVariableEntities_MethodImplementationEntities_MethodImplementationId] FOREIGN KEY ([MethodImplementationId]) REFERENCES [dbo].[MethodImplementationEntities] ([Id]) ON DELETE CASCADE
);


GO

CREATE NONCLUSTERED INDEX [IX_LocalVariableEntities_InstantiatedTypeId]
    ON [dbo].[LocalVariableEntities]([InstantiatedTypeId] ASC);


GO

CREATE NONCLUSTERED INDEX [IX_LocalVariableEntities_DataTypeId]
    ON [dbo].[LocalVariableEntities]([DataTypeId] ASC);


GO

CREATE NONCLUSTERED INDEX [IX_LocalVariableEntities_MethodImplementationId]
    ON [dbo].[LocalVariableEntities]([MethodImplementationId] ASC);


GO

CREATE TABLE [dbo].[MethodAssociations] (
    [Id]                           UNIQUEIDENTIFIER NOT NULL,
    [ParentMethodImplementationId] UNIQUEIDENTIFIER NOT NULL,
    [ChildMethodImplementationId]  UNIQUEIDENTIFIER NOT NULL,
    [AttributeInvokesId]           UNIQUEIDENTIFIER NULL,
    [InvocationType]               NVARCHAR (MAX)   NULL,
    [LocalVariableInvokesId]       UNIQUEIDENTIFIER NULL,
    [ParameterInvokesId]           UNIQUEIDENTIFIER NULL,
    [CreatedAt]                    DATETIME2 (7)    DEFAULT ('0001-01-01T00:00:00.0000000') NOT NULL,
    CONSTRAINT [PK_MethodAssociations] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_MethodAssociations_AttributeEntities_AttributeInvokesId] FOREIGN KEY ([AttributeInvokesId]) REFERENCES [dbo].[AttributeEntities] ([Id]),
    CONSTRAINT [FK_MethodAssociations_LocalVariableEntities_LocalVariableInvokesId] FOREIGN KEY ([LocalVariableInvokesId]) REFERENCES [dbo].[LocalVariableEntities] ([Id]),
    CONSTRAINT [FK_MethodAssociations_MethodImplementationEntities_ChildMethodImplementationId] FOREIGN KEY ([ChildMethodImplementationId]) REFERENCES [dbo].[MethodImplementationEntities] ([Id]),
    CONSTRAINT [FK_MethodAssociations_MethodImplementationEntities_ParentMethodImplementationId] FOREIGN KEY ([ParentMethodImplementationId]) REFERENCES [dbo].[MethodImplementationEntities] ([Id]),
    CONSTRAINT [FK_MethodAssociations_ParameterEntities_ParameterInvokesId] FOREIGN KEY ([ParameterInvokesId]) REFERENCES [dbo].[ParameterEntities] ([Id])
);


GO

CREATE NONCLUSTERED INDEX [IX_MethodAssociations_ParameterInvokesId]
    ON [dbo].[MethodAssociations]([ParameterInvokesId] ASC);


GO

CREATE NONCLUSTERED INDEX [IX_MethodAssociations_ChildMethodImplementationId]
    ON [dbo].[MethodAssociations]([ChildMethodImplementationId] ASC);


GO

CREATE NONCLUSTERED INDEX [IX_MethodAssociations_ParentMethodImplementationId]
    ON [dbo].[MethodAssociations]([ParentMethodImplementationId] ASC);


GO

CREATE NONCLUSTERED INDEX [IX_MethodAssociations_AttributeInvokesId]
    ON [dbo].[MethodAssociations]([AttributeInvokesId] ASC);


GO

CREATE NONCLUSTERED INDEX [IX_MethodAssociations_LocalVariableInvokesId]
    ON [dbo].[MethodAssociations]([LocalVariableInvokesId] ASC);


GO

CREATE TABLE [dbo].[MethodImplementationEntities] (
    [Id]                UNIQUEIDENTIFIER NOT NULL,
    [MethodSignatureId] UNIQUEIDENTIFIER NOT NULL,
    [ClassAssociatedId] UNIQUEIDENTIFIER NOT NULL,
    [InheritanceType]   INT              NOT NULL,
    [Access]            INT              NOT NULL,
    [Scope]             INT              NOT NULL,
    CONSTRAINT [PK_MethodImplementationEntities] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_MethodImplementationEntities_ClassEntities_ClassAssociatedId] FOREIGN KEY ([ClassAssociatedId]) REFERENCES [dbo].[ClassEntities] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_MethodImplementationEntities_MethodSignatureEntities_MethodSignatureId] FOREIGN KEY ([MethodSignatureId]) REFERENCES [dbo].[MethodSignatureEntities] ([Id]) ON DELETE CASCADE
);


GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_MethodImplementationEntities_MethodSignatureId]
    ON [dbo].[MethodImplementationEntities]([MethodSignatureId] ASC);


GO

CREATE NONCLUSTERED INDEX [IX_MethodImplementationEntities_ClassAssociatedId]
    ON [dbo].[MethodImplementationEntities]([ClassAssociatedId] ASC);


GO

CREATE TABLE [dbo].[MethodSignatureEntities] (
    [Id]                     UNIQUEIDENTIFIER NOT NULL,
    [Name]                   NVARCHAR (MAX)   NOT NULL,
    [ReturnTypeId]           UNIQUEIDENTIFIER NOT NULL,
    [InterfaceAssociatedId]  UNIQUEIDENTIFIER NULL,
    [MethodImplementationId] UNIQUEIDENTIFIER NULL,
    CONSTRAINT [PK_MethodSignatureEntities] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_MethodSignatureEntities_InterfaceEntities_InterfaceAssociatedId] FOREIGN KEY ([InterfaceAssociatedId]) REFERENCES [dbo].[InterfaceEntities] ([Id]) ON DELETE CASCADE
);


GO

CREATE NONCLUSTERED INDEX [IX_MethodSignatureEntities_ReturnTypeId]
    ON [dbo].[MethodSignatureEntities]([ReturnTypeId] ASC);


GO

CREATE NONCLUSTERED INDEX [IX_MethodSignatureEntities_InterfaceAssociatedId]
    ON [dbo].[MethodSignatureEntities]([InterfaceAssociatedId] ASC);


GO

CREATE TABLE [dbo].[NamespaceEntities] (
    [Id]              UNIQUEIDENTIFIER NOT NULL,
    [BaseNamespaceId] UNIQUEIDENTIFIER NULL,
    [Name]            NVARCHAR (MAX)   DEFAULT (N'') NOT NULL,
    CONSTRAINT [PK_NamespaceEntities] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_NamespaceEntities_NamespaceEntities_BaseNamespaceId] FOREIGN KEY ([BaseNamespaceId]) REFERENCES [dbo].[NamespaceEntities] ([Id])
);


GO

CREATE NONCLUSTERED INDEX [IX_NamespaceEntities_BaseNamespaceId]
    ON [dbo].[NamespaceEntities]([BaseNamespaceId] ASC);


GO

CREATE TABLE [dbo].[ParameterEntities] (
    [Id]                          UNIQUEIDENTIFIER NOT NULL,
    [Name]                        NVARCHAR (MAX)   NOT NULL,
    [DataTypeId]                  UNIQUEIDENTIFIER NOT NULL,
    [MethodSignatureAssociatedId] UNIQUEIDENTIFIER NOT NULL,
    [InstantiatedTypeId]          UNIQUEIDENTIFIER DEFAULT ('00000000-0000-0000-0000-000000000000') NOT NULL,
    CONSTRAINT [PK_ParameterEntities] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ParameterEntities_MethodSignatureEntities_MethodSignatureAssociatedId] FOREIGN KEY ([MethodSignatureAssociatedId]) REFERENCES [dbo].[MethodSignatureEntities] ([Id]) ON DELETE CASCADE
);


GO

CREATE NONCLUSTERED INDEX [IX_ParameterEntities_MethodSignatureAssociatedId]
    ON [dbo].[ParameterEntities]([MethodSignatureAssociatedId] ASC);


GO

CREATE NONCLUSTERED INDEX [IX_ParameterEntities_DataTypeId]
    ON [dbo].[ParameterEntities]([DataTypeId] ASC);


GO

CREATE NONCLUSTERED INDEX [IX_ParameterEntities_InstantiatedTypeId]
    ON [dbo].[ParameterEntities]([InstantiatedTypeId] ASC);


GO

CREATE TABLE [dbo].[PrimitiveTypeEntities] (
    [Id]              UNIQUEIDENTIFIER NOT NULL,
    [BaseNamespaceId] UNIQUEIDENTIFIER NULL,
    [Name]            NVARCHAR (MAX)   DEFAULT (N'') NOT NULL,
    CONSTRAINT [PK_PrimitiveTypeEntities] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_PrimitiveTypeEntities_NamespaceEntities_BaseNamespaceId] FOREIGN KEY ([BaseNamespaceId]) REFERENCES [dbo].[NamespaceEntities] ([Id])
);


GO

CREATE NONCLUSTERED INDEX [IX_PrimitiveTypeEntities_BaseNamespaceId]
    ON [dbo].[PrimitiveTypeEntities]([BaseNamespaceId] ASC);


GO

