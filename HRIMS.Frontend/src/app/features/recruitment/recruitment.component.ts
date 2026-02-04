import { Component, OnInit } from '@angular/core';
import { RecruitmentService } from '../../core/services/recruitment.service';
import { EmployeeService } from '../../core/services/employee.service';
import { JobOpening, Candidate } from '../../core/models/recruitment.model';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { JobFormComponent } from './job-form/job-form.component';
import { CandidateFormComponent } from './candidate-form/candidate-form.component';

@Component({
    selector: 'app-recruitment',
    templateUrl: './recruitment.component.html',
    styleUrls: ['./recruitment.component.css']
})
export class RecruitmentComponent implements OnInit {
    jobs: JobOpening[] = [];
    candidates: Candidate[] = [];
    selectedJobId?: number;
    selectedJobTitle?: string;

    constructor(
        private recruitmentService: RecruitmentService,
        private employeeService: EmployeeService,
        private dialog: MatDialog,
        private snackBar: MatSnackBar
    ) { }

    ngOnInit() {
        this.refreshJobs();
    }

    refreshJobs() {
        this.recruitmentService.getJobs().subscribe(data => this.jobs = data);
    }

    loadCandidates(jobId: number) {
        this.selectedJobId = jobId;
        this.selectedJobTitle = this.jobs.find(j => j.id === jobId)?.title;
        this.recruitmentService.getCandidates(jobId).subscribe(data => this.candidates = data);
    }

    openAddJobDialog() {
        this.employeeService.getDepartments().subscribe(departments => {
            const dialogRef = this.dialog.open(JobFormComponent, {
                width: '400px',
                data: { departments }
            });

            dialogRef.afterClosed().subscribe(result => {
                if (result) {
                    this.recruitmentService.createJob(result).subscribe(() => {
                        this.refreshJobs();
                        this.snackBar.open('Job opening created', 'Close', { duration: 3000 });
                    });
                }
            });
        });
    }

    openAddCandidateDialog() {
        if (!this.selectedJobId) return;

        const dialogRef = this.dialog.open(CandidateFormComponent, {
            width: '400px'
        });

        dialogRef.afterClosed().subscribe(result => {
            if (result) {
                const candidateData = { ...result, jobOpeningId: this.selectedJobId };
                this.recruitmentService.createCandidate(candidateData).subscribe(() => {
                    this.loadCandidates(this.selectedJobId!);
                    this.snackBar.open('Candidate added', 'Close', { duration: 3000 });
                });
            }
        });
    }

    updateStatus(id: number, status: string) {
        this.recruitmentService.updateCandidateStatus(id, status).subscribe(() => this.loadCandidates(this.selectedJobId!));
    }

    convertToEmployee(id: number) {
        this.recruitmentService.convertToEmployee(id).subscribe(() => {
            this.snackBar.open('Candidate converted to Employee successfully!', 'Close', { duration: 5000 });
            this.loadCandidates(this.selectedJobId!);
        });
    }
}
