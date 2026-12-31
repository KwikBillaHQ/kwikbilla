export interface Review {
  publicId: string; 
  customerName: string; 
  note: string | null;
  status: string; 
  currency: string; 
  total: number;
  items: ReviewLine[];
}

export interface ReviewLine {
  name: string;
  quantity: number;
  unitPrice: number;
}