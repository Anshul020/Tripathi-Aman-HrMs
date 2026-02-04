import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { JobOpening, Candidate } from '../models/recruitment.model';

@Injectable({
    providedIn: 'root'
})
export class RecruitmentService {
    private apiUrl = 'http://localhost:5000/api/recruitment';

    constructor(private http: HttpClient) { }

    getJobs(): Observable<JobOpening[]> {
        return this.http.get<JobOpening[]>(`${this.apiUrl}/jobs`);
    }

    createJob(job: any): Observable<JobOpening> {
        return this.http.post<JobOpening>(`${this.apiUrl}/jobs`, job);
    }

    getCandidates(jobId: number): Observable<Candidate[]> {
        return this.http.get<Candidate[]>(`${this.apiUrl}/candidates/${jobId}`);
    }

    createCandidate(candidate: any): Observable<Candidate> {
        return this.http.post<Candidate>(`${this.apiUrl}/candidates`, candidate);
    }

    updateCandidateStatus(id: number, status: string): Observable<void> {
        return this.http.patch<void>(`${this.apiUrl}/candidates/${id}/status`, `"${status}"`, {
            headers: { 'Content-Type': 'application/json' }
        });
    }

    convertToEmployee(id: number): Observable<void> {
        return this.http.post<void>(`${this.apiUrl}/candidates/${id}/convert`, {});
    }
}
