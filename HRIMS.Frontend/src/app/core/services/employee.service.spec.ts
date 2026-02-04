import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { EmployeeService } from './employee.service';
import { Employee } from '../models/employee.model';

describe('EmployeeService', () => {
    let service: EmployeeService;
    let httpMock: HttpTestingController;

    beforeEach(() => {
        TestBed.configureTestingModule({
            imports: [HttpClientTestingModule],
            providers: [EmployeeService]
        });
        service = TestBed.inject(EmployeeService);
        httpMock = TestBed.inject(HttpTestingController);
    });

    afterEach(() => {
        httpMock.verify();
    });

    it('should fetch employees with filters', () => {
        const mockEmployees: Employee[] = [
            { id: 1, fullName: 'John', email: 'j@t.com', phone: '1', departmentId: 1, role: 'D', dateOfJoining: '2020', salary: 1, status: 'Active' }
        ];

        service.getEmployees('John', 1, 'Active').subscribe(emps => {
            expect(emps.length).toBe(1);
            expect(emps[0].fullName).toBe('John');
        });

        const req = httpMock.expectOne(request =>
            request.url.includes('/api/employees') &&
            request.params.get('searchTerm') === 'John' &&
            request.params.get('departmentId') === '1' &&
            request.params.get('status') === 'Active'
        );
        expect(req.request.method).toBe('GET');
        req.flush(mockEmployees);
    });
});
