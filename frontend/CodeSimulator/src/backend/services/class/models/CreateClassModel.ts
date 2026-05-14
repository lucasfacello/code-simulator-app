export interface CreateClassModel {
  name: string;
  inheritance: string;
  baseClassName?: string | null;
  baseNamespaceName?: string | null;
}
