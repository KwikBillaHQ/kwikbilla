import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-footer',
  imports: [RouterLink],
  template: `
    <footer class="bar">
      <a class="brand" routerLink="/"><img src="logo.png" alt="">KwikBilla</a>
      <nav class="links">
        <a routerLink="/privacy">Privacy</a>
        <a routerLink="/terms">Terms</a>
      </nav>
    </footer>
  `,
  styles: ``
})
export class FooterComponent {

}
