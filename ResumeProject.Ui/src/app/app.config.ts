import { ApplicationConfig, provideZonelessChangeDetection } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { routes } from './app.routes';

export const applicationConfig: ApplicationConfig = {
  providers: [
    provideZonelessChangeDetection(), // Modern mode that removes zone.js requirements
    provideRouter(routes),
    provideHttpClient()
  ]
};
