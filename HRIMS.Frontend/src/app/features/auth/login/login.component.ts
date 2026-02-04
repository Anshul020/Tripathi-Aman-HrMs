import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';
import { Router, ActivatedRoute } from '@angular/router';

@Component({
    selector: 'app-login',
    templateUrl: './login.component.html',
    styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {
    loginForm!: FormGroup;
    loading = false;
    error = '';
    returnUrl: string = '/';

    constructor(
        private fb: FormBuilder,
        private authService: AuthService,
        private router: Router,
        private route: ActivatedRoute
    ) { }

    ngOnInit() {
        this.loginForm = this.fb.group({
            email: ['', [Validators.required, Validators.email]],
            password: ['', [Validators.required]]
        });
        this.returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/';
        if (this.authService.isAuthenticated) {
            this.router.navigate(['/']);
        }
    }

    onSubmit() {
        if (this.loginForm.invalid) return;
        this.loading = true;
        this.authService.login(this.loginForm.value).subscribe({
            next: () => this.router.navigate([this.returnUrl]),
            error: err => {
                this.error = 'Invalid credentials';
                this.loading = false;
            }
        });
    }
}
