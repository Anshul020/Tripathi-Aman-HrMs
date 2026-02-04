import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { Employee, Department } from '../../../core/models/employee.model';

@Component({
    selector: 'app-employee-form',
    templateUrl: './employee-form.component.html',
    styleUrls: ['./employee-form.component.css']
})
export class EmployeeFormComponent implements OnInit {
    employeeForm!: FormGroup;

    constructor(
        private fb: FormBuilder,
        public dialogRef: MatDialogRef<EmployeeFormComponent>,
        @Inject(MAT_DIALOG_DATA) public data: { employee: Employee, departments: Department[] }
    ) { }

    ngOnInit() {
        this.employeeForm = this.fb.group({
            fullName: [this.data.employee?.fullName || '', Validators.required],
            email: [this.data.employee?.email || '', [Validators.required, Validators.email]],
            phone: [this.data.employee?.phone || ''],
            departmentId: [this.data.employee?.departmentId || '', Validators.required],
            role: [this.data.employee?.role || '', Validators.required],
            salary: [this.data.employee?.salary || 0, [Validators.required, Validators.min(0)]],
            dateOfJoining: [this.data.employee ? new Date(this.data.employee.dateOfJoining) : new Date(), Validators.required]
        });
    }

    onNoClick(): void {
        this.dialogRef.close();
    }

    onSubmit() {
        if (this.employeeForm.valid) {
            this.dialogRef.close(this.employeeForm.value);
        }
    }
}
