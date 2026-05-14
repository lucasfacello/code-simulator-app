export interface ExecuteMethodModel {
    ReferenceTypeId: string;
    ObjectTypeId: string;
    MethodId: string;
    PluginName: string;
    ParameterInstances: Array<{ ParameterId: string; InstantiatedTypeName: string }>;
}
