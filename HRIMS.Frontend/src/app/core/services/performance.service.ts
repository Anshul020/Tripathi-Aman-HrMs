import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { PerformanceReview } from '../models/recruitment.model';

@Injectable({
    providedIn: 'root'
})
export class PerformanceService {
    private apiUrl = 'http://localhost:5000/api/performance';

    constructor(private http: HttpClient) { }

    getReviews(employeeId: number): Observable<PerformanceReview[]> {
        return this.http.get<PerformanceReview[]>(`${this.apiUrl}/employee/${employeeId}`);
    }

    createReview(review: any): Observable<PerformanceReview> {
        return this.http.post<PerformanceReview>(this.apiUrl, review);
    }
}
