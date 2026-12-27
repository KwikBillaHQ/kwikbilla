export interface Item {
  id: string;
  publicId: string;
  name: string;
  description: string | null;
  price: number;
  imageUrl: string | null;
  isAvailable: boolean;
}

export type ItemInput = Pick<Item, 'name' | 'description' | 'price' | 'isAvailable'>;