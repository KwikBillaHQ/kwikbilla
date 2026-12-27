import { Routes } from '@angular/router';
import { LayoutComponent } from './shared/layout.component';

export const routes: Routes = [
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
                import('./features/how-it-works/how-it-works.component').then(m => m.HowItWorksComponent) },
        { 
            path: 'pricing',
            title: 'Pricing', 
            loadComponent: () =>
                import('./features/pricing/pricing.component').then(m => m.PricingComponent) },
        { 
            path: 'privacy', 
            title: 'Privacy',
            loadComponent: () =>
                import('./features/privacy/privacy.component').then(m => m.PrivacyComponent) },
        { 
            path: 'terms', 
            title: 'Terms',
            loadComponent: () =>
                import('./features/terms/terms.component').then(m => m.TermsComponent) },
    ] 
},
];