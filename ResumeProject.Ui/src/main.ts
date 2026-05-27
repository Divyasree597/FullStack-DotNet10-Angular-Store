import { bootstrapApplication } from '@angular/platform-browser';
import { applicationConfig } from './app/app.config';
import { AppComponent } from './app/app';

bootstrapApplication(AppComponent, applicationConfig)
  .catch((err) => console.error(err));
