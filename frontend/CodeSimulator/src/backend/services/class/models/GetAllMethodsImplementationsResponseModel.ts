export interface GetAllMethodsImplementationsResponseModel {
    methodSignatureId: string;
    methodImplementationId: string;
    name: string;
    returnTypeName: string;
    inheritanceType: string;
    access: string;
    scope: string;
    parameters: Array<{
        id: string;
        name: string;
        dataTypeName: string;
    }>;
}
