import { InjectionToken, Provider } from '@angular/core';
import { environment } from '../../../environments/environment';

export const API_BASE = new InjectionToken<string>('API_BASE');

export function provideApiBase(): Provider {
  return { provide: API_BASE, useValue: environment.api || '/api' };
}
