import { Component } from '@angular/core';
import { HeaderComponent } from './header.component';
import { RouterOutlet } from '@angular/router';
import { FooterComponent } from './footer.component';


@Component({
  selector: 'app-layout',
  imports: [HeaderComponent, RouterOutlet, FooterComponent],
  template: '<app-header /><router-outlet /><app-footer />',
  styles: ``
})
export class LayoutComponent {

}
