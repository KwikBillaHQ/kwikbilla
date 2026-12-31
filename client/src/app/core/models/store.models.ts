import { Page } from "./api-response";
import { Item } from "./catalogue.models";

export interface Store {
  businessName: string;
  logoUrl: string | null;
  currency: string;
  items: Page<Item>;
}
export interface CartLine { item: Item; quantity: number; }

export interface CheckoutRequest {
  customerName: string;
  note: string;
  items: { itemId: string; quantity: number }[];
}

export interface CheckoutResult { orderId: string; confirmUrl: string; }