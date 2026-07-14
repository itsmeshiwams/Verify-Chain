import {
  ApplicationConfig,
  importProvidersFrom,
  provideBrowserGlobalErrorListeners,
  provideZoneChangeDetection
} from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http'


import { AgGridModule } from 'ag-grid-angular';
import { routes } from './app.routes';
import {provideAnimations} from '@angular/platform-browser/animations';
import {ToastrWrapperProviders} from './shared/toastr-wrapper';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes),
    provideHttpClient(),
    provideAnimations(),
    ToastrWrapperProviders,
    importProvidersFrom(AgGridModule),
  ]
};
