export type OrderTab = 'Paid' | 'Accepted' | 'Fulfilled' | 'AwaitingConfirmation';

export interface StoreOrder {
  id: string;
  publicId: string;
  customerName: string;
  customerPhone: string;
  note: string | null;
  createdAt: string;
  total: number;
  items: StoreOrderItem[];
}

export interface StoreOrderItem {
    name: string;
    quantity: number;
}