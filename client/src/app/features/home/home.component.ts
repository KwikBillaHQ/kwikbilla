import { Component, inject } from '@angular/core';
import { HowItWorksComponent } from '../how-it-works/how-it-works.component';
import { ConfigService } from '../../core/services/config.service';

@Component({
  selector: 'app-home',
  imports: [HowItWorksComponent],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss'
})
export class HomeComponent {
  config = inject(ConfigService);
}
