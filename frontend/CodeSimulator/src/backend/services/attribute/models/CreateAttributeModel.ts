export interface CreateAttributeModel {
    name: string;
    dataTypeName: string;
    access: string;
    scope: 'instance' | 'static';
    instanceDataTypeName: string;
}
