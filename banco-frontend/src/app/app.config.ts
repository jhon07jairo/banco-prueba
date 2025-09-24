import { ApplicationConfig, provideZoneChangeDetection, importProvidersFrom} from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
// import { provideAnimations } from '@angular/platform-browser/animations';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';

import { routes } from './app.routes';

export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }), 
    provideRouter(routes),
    provideHttpClient(),          // 👈 habilita HttpClient en toda la app
    //provideAnimations(),          // 👈 necesario si luego usas animaciones
    importProvidersFrom(ReactiveFormsModule),
    importProvidersFrom(FormsModule) // 👈 ngModel y forms reactivos
  ]
};
