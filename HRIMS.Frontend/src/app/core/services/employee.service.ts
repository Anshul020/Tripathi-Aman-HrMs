import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Employee, Department } from '../models/employee.model';

@Injectable({
    providedIn: 'root'
})
export class EmployeeService {
    private apiUrl = 'http://localhost:5000/api/employees';
    private deptUrl = 'http://localhost:5000/api/departments';

    constructor(private http: HttpClient) { }

    getEmployees(searchTerm?: string, departmentId?: number, status?: string): Observable<Employee[]> {
        let params = new HttpParams();
        if (searchTerm) params = params.append('searchTerm', searchTerm);
        if (departmentId) params = params.append('departmentId', departmentId.toString());
        if (status) params = params.append('status', status);

        return this.http.get<Employee[]>(this.apiUrl, { params });
    }

    getEmployeeById(id: number): Observable<Employee> {
        return this.http.get<Employee>(`${this.apiUrl}/${id}`);
    }

    createEmployee(employee: any): Observable<Employee> {
        return this.http.post<Employee>(this.apiUrl, employee);
    }

    updateEmployee(id: number, employee: any): Observable<void> {
        return this.http.put<void>(`${this.apiUrl}/${id}`, employee);
    }

    deleteEmployee(id: number): Observable<void> {
        return this.http.delete<void>(`${this.apiUrl}/${id}`);
    }

    getDepartments(): Observable<Department[]> {
        return this.http.get<Department[]>(this.deptUrl);
    }
}
