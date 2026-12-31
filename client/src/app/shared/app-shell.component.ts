import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-app-shell',
  imports: [RouterOutlet],
  template: `
    <div class="app-shell">
      <header class="shell-bar">
        <img src="logo.png" alt=""><span>KwikBilla</span>
      </header>
      <router-outlet />
      <footer>Secured by KwikBilla · <a href="/privacy" target="_blank">Privacy</a></footer>
    </div>
  `,
  styles: ``
})
export class AppShellComponent {

}
