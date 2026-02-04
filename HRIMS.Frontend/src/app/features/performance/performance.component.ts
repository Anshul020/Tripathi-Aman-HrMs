import { Component, OnInit } from '@angular/core';
import { EmployeeService } from '../../core/services/employee.service';
import { PerformanceService } from '../../core/services/performance.service';
import { Employee } from '../../core/models/employee.model';
import { PerformanceReview } from '../../core/models/recruitment.model';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
    selector: 'app-performance',
    templateUrl: './performance.component.html',
    styleUrls: ['./performance.component.css']
})
export class PerformanceComponent implements OnInit {
    employees: Employee[] = [];
    selectedEmployee?: Employee;
    reviews: PerformanceReview[] = [];
    reviewForm!: FormGroup;

    constructor(
        private employeeService: EmployeeService,
        private performanceService: PerformanceService,
        private fb: FormBuilder,
        private snackBar: MatSnackBar
    ) { }

    ngOnInit() {
        this.employeeService.getEmployees().subscribe((data: Employee[]) => this.employees = data);
        this.initForm();
    }

    initForm() {
        this.reviewForm = this.fb.group({
            rating: [5, [Validators.required, Validators.min(1), Validators.max(5)]],
            comments: ['', Validators.required],
            reviewPeriod: ['Q1 2024', Validators.required]
        });
    }

    onSelectEmployee(emp: Employee) {
        this.selectedEmployee = emp;
        this.performanceService.getReviews(emp.id).subscribe((data: PerformanceReview[]) => this.reviews = data);
    }

    onSubmitReview() {
        if (this.reviewForm.valid && this.selectedEmployee) {
            const reviewData = {
                ...this.reviewForm.value,
                employeeId: this.selectedEmployee.id
            };
            this.performanceService.createReview(reviewData).subscribe(() => {
                if (this.selectedEmployee) {
                    this.onSelectEmployee(this.selectedEmployee);
                }
                this.reviewForm.patchValue({ comments: '' });
                this.snackBar.open('Review submitted successfully', 'Close', { duration: 3000 });
            });
        }
    }
}
