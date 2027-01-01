export interface OverviewDashboard {
  collected: number; paidCount: number;
  outstanding: number; unpaidCount: number;
  fees: number; merchantShare: number;
  orderStatuses: OrderStatus[];
  daily: DailySales[];
  topItems: TopItem[];
  otherItemsQuantity: number;
}

export interface OrderStatus {
    status: string;
    count: number;
    value: number;
}

export interface DailySales {
    date: string;
    total: number;
}

export interface TopItem{
    name: string;
    quantity: number;
}