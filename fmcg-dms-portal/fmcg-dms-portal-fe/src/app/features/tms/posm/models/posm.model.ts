export interface Posm {
  id: string;
  code: string;
  name: string;
  type?: string | null;
  unitCost: number;
  onHandQty: number;
}
export interface CreatePosmRequest {
  code: string;
  name: string;
  unitCost: number;
  type?: string | null;
  onHandQty?: number;
}
