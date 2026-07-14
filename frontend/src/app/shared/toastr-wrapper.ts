import { importProvidersFrom } from '@angular/core';
import { ToastrModule } from 'ngx-toastr';

export const ToastrWrapperProviders = [
  importProvidersFrom(
    ToastrModule.forRoot({
      positionClass: 'toast-top-right',
      timeOut: 3000,
      preventDuplicates: true,
    })
  )
];
