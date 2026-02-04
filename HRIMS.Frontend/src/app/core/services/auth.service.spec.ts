import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { AuthService } from './auth.service';

describe('AuthService', () => {
    let service: AuthService;
    let httpMock: HttpTestingController;

    beforeEach(() => {
        TestBed.configureTestingModule({
            imports: [HttpClientTestingModule],
            providers: [AuthService]
        });
        service = TestBed.inject(AuthService);
        httpMock = TestBed.inject(HttpTestingController);
    });

    afterEach(() => {
        httpMock.verify();
        localStorage.clear();
    });

    it('should be created', () => {
        expect(service).toBeTruthy();
    });

    it('should login and save user to localStorage', () => {
        const mockResponse = {
            isSuccess: true,
            message: 'Logged in',
            token: 'fake-jwt',
            fullName: 'Admin',
            role: 'Admin'
        };

        service.login({ email: 'admin@hrims.com', password: 'password' }).subscribe(user => {
            expect(user.token).toBe('fake-jwt');
            expect(localStorage.getItem('currentUser')).toBeTruthy();
        });

        const req = httpMock.expectOne('http://localhost:5000/api/auth/login');
        expect(req.request.method).toBe('POST');
        req.flush(mockResponse);
    });

    it('should logout and clear localStorage', () => {
        localStorage.setItem('currentUser', JSON.stringify({ token: 'test' }));
        service.logout();
        expect(service.isAuthenticated).toBeFalse();
        expect(localStorage.getItem('currentUser')).toBeFalsy();
    });
});
