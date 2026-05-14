export interface MethodSignatureModel {
  id: string;
  name: string;
  returnTypeName: string;
  parameters: Array<{ name: string; dataTypeName: string }>;
}
