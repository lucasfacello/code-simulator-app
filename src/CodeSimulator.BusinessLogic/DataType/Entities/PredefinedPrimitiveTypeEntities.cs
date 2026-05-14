namespace CodeSimulator.BusinessLogic.DataType.Entities;

public static class PredefinedPrimitiveTypeEntities
{
    private static readonly Guid IdBool = Guid.Parse("a1a1a1a1-a1a1-4a1a-a1a1-000000000001");
    private static readonly Guid IdByte = Guid.Parse("a1a1a1a1-a1a1-4a1a-a1a1-000000000002");
    private static readonly Guid IdSbyte = Guid.Parse("a1a1a1a1-a1a1-4a1a-a1a1-000000000003");
    private static readonly Guid IdChar = Guid.Parse("a1a1a1a1-a1a1-4a1a-a1a1-000000000004");
    private static readonly Guid IdDecimal = Guid.Parse("a1a1a1a1-a1a1-4a1a-a1a1-000000000005");
    private static readonly Guid IdDouble = Guid.Parse("a1a1a1a1-a1a1-4a1a-a1a1-000000000006");
    private static readonly Guid IdFloat = Guid.Parse("a1a1a1a1-a1a1-4a1a-a1a1-000000000007");
    private static readonly Guid IdInt = Guid.Parse("a1a1a1a1-a1a1-4a1a-a1a1-000000000008");
    private static readonly Guid IdUint = Guid.Parse("a1a1a1a1-a1a1-4a1a-a1a1-000000000009");
    private static readonly Guid IdNint = Guid.Parse("a1a1a1a1-a1a1-4a1a-a1a1-00000000000a");
    private static readonly Guid IdNuint = Guid.Parse("a1a1a1a1-a1a1-4a1a-a1a1-00000000000b");
    private static readonly Guid IdLong = Guid.Parse("a1a1a1a1-a1a1-4a1a-a1a1-00000000000c");
    private static readonly Guid IdUlong = Guid.Parse("a1a1a1a1-a1a1-4a1a-a1a1-00000000000d");
    private static readonly Guid IdShort = Guid.Parse("a1a1a1a1-a1a1-4a1a-a1a1-00000000000e");
    private static readonly Guid IdUShort = Guid.Parse("a1a1a1a1-a1a1-4a1a-a1a1-00000000000f");
    private static readonly Guid IdVoid = Guid.Parse("a1a1a1a1-a1a1-4a1a-a1a1-000000000000");

    public static readonly PrimitiveTypeEntity Bool = new PrimitiveTypeEntity
    {
        Id = IdBool,
        Name = "bool"
    };

    public static readonly PrimitiveTypeEntity Byte = new PrimitiveTypeEntity
    {
        Id = IdByte,
        Name = "byte"
    };

    public static readonly PrimitiveTypeEntity Sbyte = new PrimitiveTypeEntity
    {
        Id = IdSbyte,
        Name = "sbyte"
    };

    public static readonly PrimitiveTypeEntity Char = new PrimitiveTypeEntity
    {
        Id = IdChar,
        Name = "char"
    };

    public static readonly PrimitiveTypeEntity Decimal = new PrimitiveTypeEntity
    {
        Id = IdDecimal,
        Name = "decimal"
    };

    public static readonly PrimitiveTypeEntity Double = new PrimitiveTypeEntity
    {
        Id = IdDouble,
        Name = "double"
    };

    public static readonly PrimitiveTypeEntity Float = new PrimitiveTypeEntity
    {
        Id = IdFloat,
        Name = "float"
    };

    public static readonly PrimitiveTypeEntity Int = new PrimitiveTypeEntity
    {
        Id = IdInt,
        Name = "int"
    };

    public static readonly PrimitiveTypeEntity Uint = new PrimitiveTypeEntity
    {
        Id = IdUint,
        Name = "uint"
    };

    public static readonly PrimitiveTypeEntity Nint = new PrimitiveTypeEntity
    {
        Id = IdNint,
        Name = "nint"
    };

    public static readonly PrimitiveTypeEntity Nuint = new PrimitiveTypeEntity
    {
        Id = IdNuint,
        Name = "nuint"
    };

    public static readonly PrimitiveTypeEntity Long = new PrimitiveTypeEntity
    {
        Id = IdLong,
        Name = "long"
    };

    public static readonly PrimitiveTypeEntity Ulong = new PrimitiveTypeEntity
    {
        Id = IdUlong,
        Name = "ulong"
    };

    public static readonly PrimitiveTypeEntity Short = new PrimitiveTypeEntity
    {
        Id = IdShort,
        Name = "short"
    };

    public static readonly PrimitiveTypeEntity UShort = new PrimitiveTypeEntity
    {
        Id = IdUShort,
        Name = "ushort"
    };

    public static readonly PrimitiveTypeEntity Void = new PrimitiveTypeEntity
    {
        Id = IdVoid,
        Name = "void"
    };
}
