import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { Api } from '../../services/api/api';
import {Router} from '@angular/router';


@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    FormsModule,
  ],
  // template:'hello world',
  templateUrl: './login.html',
  styleUrls: ['./login.css']
})
export class Login {
  email = '';
  password = '';
  loading = false;

  constructor(private api: Api, private toastr: ToastrService ,private  router: Router) { }

  onSubmit() {
    if (!this.email || !this.password) {
      this.toastr.error('Email and password are required', 'Error');
      return;
    }

    this.loading = true;

    this.api.login(this.email, this.password).subscribe({
      next: (response: any) => {
        this.loading = false;

        // Handle success and other non-500 errors
        if (response.success) {
          this.router.navigate(['dashboard']);
          this.toastr.success(response.message, 'Success');
        } else {
          this.toastr.error(response.message || 'Login failed', 'Error');
        }
      },
      error: (error: any) => {
        this.loading = false;

        // Check for 500 error
        if (error.status === 500) {
          console.error('Server error', error);
          return; // Do not show toast
        }

        // Show toast for other errors (400, 401, 404, etc.)
        const message =
          error?.error?.message ||
          error?.error?.errors?.join(', ') ||
          'An error occurred';
        this.toastr.error(message, 'Error');
      }
    });
  }
}
