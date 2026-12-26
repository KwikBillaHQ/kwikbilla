import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ConfigService } from '../core/services/config.service';

@Component({
  selector: 'app-header',
  imports: [RouterLink],
  template: `
     <header class="bar">
      <a class="brand" routerLink="/"><img src="logo.png" alt="">KwikBilla</a>
      <nav class="links">
        <a routerLink="/how-it-works">How it works</a>
        <a routerLink="/pricing">Pricing</a>
        <a class="btn" [attr.href]="config.whatsAppUrl()">Start on WhatsApp</a>
      </nav>
    </header>
  `,
  styles: ``
})
export class HeaderComponent {
  config = inject(ConfigService);
}
