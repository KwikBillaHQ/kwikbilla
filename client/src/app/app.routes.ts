import { Routes } from '@angular/router';
import { LayoutComponent } from './shared/layout.component';
import { AppShellComponent } from './shared/app-shell.component';

export const routes: Routes = [
  {
  path: '',
  component: AppShellComponent,
  children: [
      {
        path: 'onboarding',
        title: 'Set up your business',
        loadComponent: () =>
          import('./features/onboarding/onboarding.component').then(m => m.OnboardingComponent),
      },
      { 
        path: 'catalogue', 
        title: 'My items', 
        loadComponent: () =>
        import('./features/catalogue/catalogue.component').then(m => m.CatalogueComponent) 
      }, 
      { 
        path: 's/:storeId', 
        title: 'Order', 
        loadComponent: () =>
            import('./features/store/store.component').then(m => m.StoreComponent) 
      },
      { 
        path: 'review-order', 
        title: 'Review order', 
        loadComponent: () =>
            import('./features/review-order/review-order.component').then(m => m.ReviewOrderComponent) 
      },
      { 
        path: 'r/:invoiceId', 
        title: 'Receipt', 
        loadComponent: () =>
          import('./features/receipt/receipt.component').then(m => m.ReceiptComponent) 
      },
      { 
        path: 'my-store', 
        title: 'My store', 
        loadComponent: () =>
          import('./features/my-store/my-store.component').then(m => m.MyStoreComponent) 
      },
    ],
  },
  { 
    path: '', 
    component: LayoutComponent, 
    children: [
        {
        path: '',
        title: 'Home',
        loadComponent: () =>
          import('./features/home/home.component').then(m => m.HomeComponent),
        },
        { 
            path: 'how-it-works', 
            title: 'How it works',
            loadComponent: () =>
                import('./features/how-it-works/how-it-works.component').then(m => m.HowItWorksComponent) 
        },
        { 
            path: 'pricing',
            title: 'Pricing', 
            loadComponent: () =>
                import('./features/pricing/pricing.component').then(m => m.PricingComponent) 
        },
        { 
            path: 'privacy', 
            title: 'Privacy',
            loadComponent: () =>
                import('./features/privacy/privacy.component').then(m => m.PrivacyComponent) 
        },
        { 
            path: 'terms', 
            title: 'Terms',
            loadComponent: () =>
                import('./features/terms/terms.component').then(m => m.TermsComponent) 
        },
    ] 
},
];